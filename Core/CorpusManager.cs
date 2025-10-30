using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// Corpus manager for handling training data and lexicon management
    /// </summary>
    public class CorpusManager
    {
        private readonly FileManager _fileManager;
        private readonly Logger _logger;
        private readonly ConfigManager _configManager;
        
        private List<LinguisticMolecule> _molecules;
        private Dictionary<string, Utils.LexiconEntry> _lexicon;
        private readonly object _lockObject = new object();
        
        public event EventHandler<CorpusUpdatedEventArgs> CorpusUpdated;
        public event EventHandler<LexiconUpdatedEventArgs> LexiconUpdated;
        
        public CorpusManager(FileManager fileManager, Logger logger, ConfigManager configManager)
        {
            _fileManager = fileManager;
            _logger = logger;
            _configManager = configManager;
            
            _molecules = new List<LinguisticMolecule>();
            _lexicon = new Dictionary<string, Utils.LexiconEntry>();
            
            LoadData();
        }
        
        /// <summary>
        /// Load existing data from files
        /// </summary>
        private void LoadData()
        {
            try
            {
                _logger.LogInformation("CorpusManager", "Loading corpus data...");
                
                // Load training data
                _molecules = _fileManager.LoadTrainingData();
                _logger.LogInformation("CorpusManager", $"Loaded {_molecules.Count} training molecules");
                
                // Load lexicon
                _lexicon = _fileManager.LoadLexicon();
                _logger.LogInformation("CorpusManager", $"Loaded {_lexicon.Count} lexicon entries");
                
                _logger.LogInformation("CorpusManager", "Corpus data loaded successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to load corpus data", ex);
            }
        }
        
        /// <summary>
        /// Add molecules to corpus (incremental)
        /// </summary>
        public bool AddMolecules(List<LinguisticMolecule> molecules)
        {
            if (molecules == null || !molecules.Any())
            {
                _logger.LogWarning("CorpusManager", "No molecules to add");
                return false;
            }
            
            try
            {
                lock (_lockObject)
                {
                    int initialCount = _molecules.Count;
                    
                    // Filter duplicates if enabled
                    var moleculesToAdd = molecules;
                    if (_configManager.GetProperty<bool>("PreventDuplicates", true))
                    {
                        moleculesToAdd = FilterDuplicateMolecules(molecules);
                        _logger.LogInformation("CorpusManager", $"Filtered {molecules.Count - moleculesToAdd.Count} duplicate molecules");
                    }
                    
                    if (!moleculesToAdd.Any())
                    {
                        _logger.LogInformation("CorpusManager", "No new molecules to add after filtering");
                        return true;
                    }
                    
                    // Add molecules
                    _molecules.AddRange(moleculesToAdd);
                    
                    // Update lexicon
                    UpdateLexicon(moleculesToAdd);
                    
                    // Save data
                    bool saved = SaveData();
                    if (saved)
                    {
                        _logger.LogInformation("CorpusManager", $"Added {moleculesToAdd.Count} molecules to corpus. Total: {_molecules.Count}");
                        
                        // Raise event
                        CorpusUpdated?.Invoke(this, new CorpusUpdatedEventArgs
                        {
                            AddedCount = moleculesToAdd.Count,
                            TotalCount = _molecules.Count,
                            Operation = "Add"
                        });
                        
                        return true;
                    }
                    else
                    {
                        // Revert changes if save failed
                        _molecules.RemoveRange(initialCount, moleculesToAdd.Count);
                        _logger.LogError("CorpusManager", "Failed to save data, changes reverted");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to add molecules to corpus", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Add single molecule to corpus
        /// </summary>
        public bool AddMolecule(LinguisticMolecule molecule)
        {
            if (molecule == null)
            {
                _logger.LogWarning("CorpusManager", "Cannot add null molecule");
                return false;
            }
            
            return AddMolecules(new List<LinguisticMolecule> { molecule });
        }
        
        /// <summary>
        /// Add molecules as new corpus (replace existing)
        /// </summary>
        public bool AddMoleculesNew(List<LinguisticMolecule> molecules)
        {
            if (molecules == null || !molecules.Any())
            {
                _logger.LogWarning("CorpusManager", "No molecules to add");
                return false;
            }
            
            try
            {
                lock (_lockObject)
                {
                    // Replace existing molecules
                    _molecules = new List<LinguisticMolecule>(molecules);
                    
                    // Rebuild lexicon
                    RebuildLexicon();
                    
                    // Save data
                    bool saved = SaveData();
                    if (saved)
                    {
                        _logger.LogInformation("CorpusManager", $"Created new corpus with {_molecules.Count} molecules");
                        
                        // Raise event
                        CorpusUpdated?.Invoke(this, new CorpusUpdatedEventArgs
                        {
                            AddedCount = _molecules.Count,
                            TotalCount = _molecules.Count,
                            Operation = "Replace"
                        });
                        
                        return true;
                    }
                    else
                    {
                        _logger.LogError("CorpusManager", "Failed to save new corpus");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to create new corpus", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Remove molecules from corpus
        /// </summary>
        public bool RemoveMolecules(List<LinguisticMolecule> molecules)
        {
            if (molecules == null || !molecules.Any())
            {
                _logger.LogWarning("CorpusManager", "No molecules to remove");
                return false;
            }
            
            try
            {
                lock (_lockObject)
                {
                    int removedCount = 0;
                    
                    foreach (var molecule in molecules)
                    {
                        if (_molecules.Remove(molecule))
                        {
                            removedCount++;
                        }
                    }
                    
                    if (removedCount > 0)
                    {
                        // Update lexicon
                        RebuildLexicon();
                        
                        // Save data
                        bool saved = SaveData();
                        if (saved)
                        {
                            _logger.LogInformation("CorpusManager", $"Removed {removedCount} molecules from corpus. Total: {_molecules.Count}");
                            
                            // Raise event
                            CorpusUpdated?.Invoke(this, new CorpusUpdatedEventArgs
                            {
                                RemovedCount = removedCount,
                                TotalCount = _molecules.Count,
                                Operation = "Remove"
                            });
                            
                            return true;
                        }
                        else
                        {
                            _logger.LogError("CorpusManager", "Failed to save data after removal");
                            return false;
                        }
                    }
                    else
                    {
                        _logger.LogInformation("CorpusManager", "No molecules were removed (not found in corpus)");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to remove molecules from corpus", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Update molecule in corpus
        /// </summary>
        public bool UpdateMolecule(LinguisticMolecule oldMolecule, LinguisticMolecule newMolecule)
        {
            if (oldMolecule == null || newMolecule == null)
            {
                _logger.LogWarning("CorpusManager", "Cannot update null molecules");
                return false;
            }
            
            try
            {
                lock (_lockObject)
                {
                    int index = _molecules.IndexOf(oldMolecule);
                    if (index >= 0)
                    {
                        _molecules[index] = newMolecule;
                        
                        // Update lexicon
                        RebuildLexicon();
                        
                        // Save data
                        bool saved = SaveData();
                        if (saved)
                        {
                            _logger.LogInformation("CorpusManager", "Updated molecule in corpus");
                            
                            // Raise event
                            CorpusUpdated?.Invoke(this, new CorpusUpdatedEventArgs
                            {
                                UpdatedCount = 1,
                                TotalCount = _molecules.Count,
                                Operation = "Update"
                            });
                            
                            return true;
                        }
                        else
                        {
                            // Revert change
                            _molecules[index] = oldMolecule;
                            _logger.LogError("CorpusManager", "Failed to save updated molecule");
                            return false;
                        }
                    }
                    else
                    {
                        _logger.LogWarning("CorpusManager", "Molecule not found in corpus for update");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to update molecule in corpus", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Clear all corpus data
        /// </summary>
        public bool Clear()
        {
            try
            {
                lock (_lockObject)
                {
                    int moleculeCount = _molecules.Count;
                    int lexiconCount = _lexicon.Count;
                    
                    _molecules.Clear();
                    _lexicon.Clear();
                    
                    // Save empty data
                    bool saved = SaveData();
                    if (saved)
                    {
                        _logger.LogInformation("CorpusManager", $"Cleared corpus data ({moleculeCount} molecules, {lexiconCount} lexicon entries)");
                        
                        // Raise events
                        CorpusUpdated?.Invoke(this, new CorpusUpdatedEventArgs
                        {
                            RemovedCount = moleculeCount,
                            TotalCount = 0,
                            Operation = "Clear"
                        });
                        
                        LexiconUpdated?.Invoke(this, new LexiconUpdatedEventArgs
                        {
                            AddedCount = 0,
                            RemovedCount = lexiconCount,
                            TotalCount = 0,
                            Operation = "Clear"
                        });
                        
                        return true;
                    }
                    else
                    {
                        _logger.LogError("CorpusManager", "Failed to save cleared corpus");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to clear corpus", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Filter duplicate molecules
        /// </summary>
        private List<LinguisticMolecule> FilterDuplicateMolecules(List<LinguisticMolecule> molecules)
        {
            List<LinguisticMolecule> uniqueMolecules = new List<LinguisticMolecule>();
            
            foreach (var newMolecule in molecules)
            {
                bool isDuplicate = false;
                string newText = newMolecule.OriginalText.ToLower().Trim();
                
                foreach (var existingMolecule in _molecules)
                {
                    string existingText = existingMolecule.OriginalText.ToLower().Trim();
                    
                    // Check for exact match or high similarity
                    if (newText == existingText || 
                        LinguisticModels.CalculateSemanticSimilarity(newText, existingText) > 0.9)
                    {
                        isDuplicate = true;
                        break;
                    }
                }
                
                if (!isDuplicate)
                {
                    uniqueMolecules.Add(newMolecule);
                }
            }
            
            return uniqueMolecules;
        }
        
        /// <summary>
        /// Update lexicon with new molecules
        /// </summary>
        private void UpdateLexicon(List<LinguisticMolecule> molecules)
        {
            foreach (var molecule in molecules)
            {
                foreach (var atom in molecule.Atoms)
                {
                    string key = atom.Text.ToLower();
                    
                    if (_lexicon.ContainsKey(key))
                    {
                        // Update existing entry
                        var entry = _lexicon[key];
                        entry.Frequency++;
                        entry.LastSeen = DateTime.Now;
                        
                        // Update physical properties (average)
                        entry.Charge = (entry.Charge + atom.Charge) / 2.0;
                        entry.Mass = (entry.Mass + atom.Mass) / 2.0;
                        entry.Energy = (entry.Energy + atom.Energy) / 2.0;
                        entry.Spin = (entry.Spin + atom.Spin) / 2.0;
                        entry.Entropy = (entry.Entropy + atom.Entropy) / 2.0;
                        
                        // Add context
                        string context = molecule.OriginalText;
                        if (!entry.Contexts.Contains(context))
                        {
                            entry.Contexts.Add(context);
                        }
                    }
                    else
                    {
                        // Create new entry
                        var entry = new Utils.LexiconEntry
                        {
                            Token = atom.Text,
                            Charge = atom.Charge,
                            Mass = atom.Mass,
                            Energy = atom.Energy,
                            Spin = atom.Spin,
                            Entropy = atom.Entropy,
                            SenseProbabilities = new Dictionary<string, double>(atom.SenseProbabilities),
                            Language = atom.Language,
                            Type = atom.Type,
                            Frequency = 1,
                            LastSeen = DateTime.Now,
                            Contexts = new List<string> { molecule.OriginalText }
                        };
                        
                        _lexicon[key] = entry;
                    }
                }
            }
            
            _logger.LogInformation("CorpusManager", $"Updated lexicon with {_lexicon.Count} entries");
        }
        
        /// <summary>
        /// Rebuild lexicon from all molecules
        /// </summary>
        private void RebuildLexicon()
        {
            _lexicon.Clear();
            
            foreach (var molecule in _molecules)
            {
                foreach (var atom in molecule.Atoms)
                {
                    string key = atom.Text.ToLower();
                    
                    if (_lexicon.ContainsKey(key))
                    {
                        var entry = _lexicon[key];
                        entry.Frequency++;
                        entry.LastSeen = DateTime.Now;
                        
                        // Update averages
                        entry.Charge = (entry.Charge + atom.Charge) / 2.0;
                        entry.Mass = (entry.Mass + atom.Mass) / 2.0;
                        entry.Energy = (entry.Energy + atom.Energy) / 2.0;
                        entry.Spin = (entry.Spin + atom.Spin) / 2.0;
                        entry.Entropy = (entry.Entropy + atom.Entropy) / 2.0;
                        
                        string context = molecule.OriginalText;
                        if (!entry.Contexts.Contains(context))
                        {
                            entry.Contexts.Add(context);
                        }
                    }
                    else
                    {
                        var entry = new Utils.LexiconEntry
                        {
                            Token = atom.Text,
                            Charge = atom.Charge,
                            Mass = atom.Mass,
                            Energy = atom.Energy,
                            Spin = atom.Spin,
                            Entropy = atom.Entropy,
                            SenseProbabilities = new Dictionary<string, double>(atom.SenseProbabilities),
                            Language = atom.Language,
                            Type = atom.Type,
                            Frequency = 1,
                            LastSeen = DateTime.Now,
                            Contexts = new List<string> { molecule.OriginalText }
                        };
                        
                        _lexicon[key] = entry;
                    }
                }
            }
            
            _logger.LogInformation("CorpusManager", $"Rebuilt lexicon with {_lexicon.Count} entries");
        }
        
        /// <summary>
        /// Save data to files
        /// </summary>
        /// <summary>
        /// Save corpus data to specific file
        /// </summary>
        public bool SaveCorpusData(string filePath)
        {
            try
            {
                var corpusData = new
                {
                    SavedAt = DateTime.Now,
                    MoleculesCount = _molecules.Count,
                    LexiconCount = _lexicon.Count,
                    Molecules = _molecules.Select(m => new
                    {
                        m.OriginalText,
                        m.Type,
                        m.Language,
                        m.CreatedAt,
                        m.TotalEnergy,
                        m.TotalCharge,
                        m.Stability,
                        m.GoldenRatio
                    }).ToList(),
                    Lexicon = _lexicon.Select(l => new
                    {
                        l.Value.Token,
                        l.Value.Charge,
                        l.Value.Mass,
                        l.Value.Energy,
                        l.Value.Spin,
                        l.Value.Entropy,
                        l.Value.Language,
                        l.Value.Type,
                        l.Value.Frequency
                    }).ToList(),
                    Version = "1.0"
                };
                
                var json = System.Text.Json.JsonSerializer.Serialize(corpusData, new System.Text.Json.JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                
                File.WriteAllText(filePath, json, Encoding.UTF8);
                _logger.LogInformation("CorpusManager", $"Corpus data saved to: {filePath}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", $"Failed to save corpus data to {filePath}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Save data (private method)
        /// </summary>
        private bool SaveData()
        {
            try
            {
                bool moleculesSaved = _fileManager.SaveTrainingData(_molecules);
                bool lexiconSaved = _fileManager.SaveLexicon(_lexicon);
                
                return moleculesSaved && lexiconSaved;
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to save corpus data", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Get all molecules
        /// </summary>
        public List<LinguisticMolecule> GetMolecules()
        {
            lock (_lockObject)
            {
                return new List<LinguisticMolecule>(_molecules);
            }
        }
        
        /// <summary>
        /// Get molecules by type
        /// </summary>
        public List<LinguisticMolecule> GetMoleculesByType(MoleculeType type)
        {
            lock (_lockObject)
            {
                return _molecules.Where(m => m.Type == type).ToList();
            }
        }
        
        /// <summary>
        /// Get molecules by language
        /// </summary>
        public List<LinguisticMolecule> GetMoleculesByLanguage(Language language)
        {
            lock (_lockObject)
            {
                return _molecules.Where(m => m.Language == language).ToList();
            }
        }
        
        /// <summary>
        /// Get molecules in date range
        /// </summary>
        public List<LinguisticMolecule> GetMoleculesByDateRange(DateTime startDate, DateTime endDate)
        {
            lock (_lockObject)
            {
                return _molecules.Where(m => m.CreatedAt >= startDate && m.CreatedAt <= endDate).ToList();
            }
        }
        
        /// <summary>
        /// Search molecules by text
        /// </summary>
        public List<LinguisticMolecule> SearchMolecules(string searchText, bool caseSensitive = false)
        {
            if (string.IsNullOrEmpty(searchText))
                return new List<LinguisticMolecule>();
            
            lock (_lockObject)
            {
                StringComparison comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
                
                if (caseSensitive)
                {
                    return _molecules.Where(m => m.OriginalText.Contains(searchText)).ToList();
                }
                else
                {
                    return _molecules.Where(m => m.OriginalText.ToLower().Contains(searchText.ToLower())).ToList();
                }
            }
        }
        
        /// <summary>
        /// Check if corpus contains molecule
        /// </summary>
        public bool ContainsMolecule(LinguisticMolecule molecule)
        {
            if (molecule == null) return false;
            
            lock (_lockObject)
            {
                string searchText = molecule.OriginalText.ToLower().Trim();
                
                return _molecules.Any(m => 
                {
                    string existingText = m.OriginalText.ToLower().Trim();
                    return existingText == searchText || 
                           LinguisticModels.CalculateSemanticSimilarity(searchText, existingText) > 0.9;
                });
            }
        }
        
        /// <summary>
        /// Get total molecules count
        /// </summary>
        public int GetTotalMolecules()
        {
            lock (_lockObject)
            {
                return _molecules.Count;
            }
        }
        
        /// <summary>
        /// Get average stability
        /// </summary>
        public double GetAverageStability()
        {
            lock (_lockObject)
            {
                return _molecules.Any() ? _molecules.Average(m => m.Stability) : 0.0;
            }
        }
        
        /// <summary>
        /// Get average golden ratio
        /// </summary>
        public double GetAverageGoldenRatio()
        {
            lock (_lockObject)
            {
                return _molecules.Any() ? _molecules.Average(m => m.GoldenRatio) : 0.0;
            }
        }
        
        /// <summary>
        /// Add training data (simple text and language)
        /// </summary>
        public bool AddTrainingData(string text, string language)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return false;

                // Create a simple molecule from the text
                var molecule = new LinguisticMolecule
                {
                    OriginalText = text.Trim(),
                    Language = ParseLanguage(language),
                    Type = MoleculeType.Text,
                    CreatedAt = DateTime.Now,
                    Confidence = 1.0
                };

                // Add basic atoms (words)
                var words = text.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    if (!string.IsNullOrWhiteSpace(word))
                    {
                        var atom = new LinguisticAtom
                        {
                            Text = word.Trim(),
                            Language = ParseLanguage(language),
                            Type = AtomType.Word,
                            Mass = 1.0,
                            Energy = 1.0,
                            Charge = 0.0,
                            Spin = 0.5,
                            Entropy = 0.0
                        };
                        molecule.Atoms.Add(atom);
                    }
                }

                return AddMolecule(molecule);
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", $"Failed to add training data: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Add training data (TrainingData object)
        /// </summary>
        public bool AddTrainingData(TrainingData trainingData)
        {
            try
            {
                if (trainingData == null || string.IsNullOrWhiteSpace(trainingData.Text))
                    return false;

                return AddTrainingData(trainingData.Text, trainingData.Language);
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", $"Failed to add training data from object: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Get lexicon count
        /// </summary>
        public int GetLexiconCount()
        {
            lock (_lockObject)
            {
                return _lexicon.Count;
            }
        }
        
        /// <summary>
        /// Parse language string to Language enum
        /// </summary>
        private Language ParseLanguage(string language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return Language.Unknown;
            
            return language.ToLowerInvariant() switch
            {
                "ar" or "arabic" => Language.Arabic,
                "en" or "english" => Language.English,
                "fr" or "french" => Language.French,
                "de" or "german" => Language.German,
                "es" or "spanish" => Language.Spanish,
                "zh" or "chinese" => Language.Chinese,
                "ja" or "japanese" => Language.Japanese,
                "ru" or "russian" => Language.Russian,
                "ur" or "urdu" => Language.Urdu,
                "fa" or "persian" => Language.Persian,
                "he" or "hebrew" => Language.Hebrew,
                _ => Language.Unknown
            };
        }
        
        /// <summary>
        /// Get model accuracy based on actual corpus analysis
        /// </summary>
        public double GetModelAccuracy()
        {
            lock (_lockObject)
            {
                if (!_molecules.Any()) return 0.0;
                
                double avgStability = GetAverageStability();
                double avgGoldenRatio = GetAverageGoldenRatio();
                double goldenRatioTarget = _configManager.GetProperty<double>("TargetGoldenRatio", GoldenRatioModels.Phi);
                double goldenRatioAccuracy = 1.0 - Math.Abs(avgGoldenRatio - goldenRatioTarget) / goldenRatioTarget;
                
                // Calculate linguistic coherence
                double linguisticCoherence = CalculateLinguisticCoherence();
                
                // Calculate structural integrity
                double structuralIntegrity = CalculateStructuralIntegrity();
                
                // Calculate semantic consistency
                double semanticConsistency = CalculateSemanticConsistency();
                
                // Weighted average of all accuracy metrics
                return (avgStability * 0.3 + goldenRatioAccuracy * 0.25 + 
                       linguisticCoherence * 0.2 + structuralIntegrity * 0.15 + 
                       semanticConsistency * 0.1);
            }
        }
        
        /// <summary>
        /// Calculate linguistic coherence of the corpus
        /// </summary>
        private double CalculateLinguisticCoherence()
        {
            if (!_molecules.Any()) return 0.0;
            
            var coherenceScores = new List<double>();
            
            foreach (var molecule in _molecules)
            {
                if (molecule.Atoms.Count < 2) continue;
                
                // Calculate internal coherence based on atom relationships
                double totalCoherence = 0.0;
                int comparisons = 0;
                
                for (int i = 0; i < molecule.Atoms.Count; i++)
                {
                    for (int j = i + 1; j < molecule.Atoms.Count; j++)
                    {
                        var atom1 = molecule.Atoms[i];
                        var atom2 = molecule.Atoms[j];
                        
                        // Language compatibility
                        double languageScore = (atom1.Language == atom2.Language) ? 1.0 : 0.5;
                        
                        // Type compatibility
                        double typeScore = (atom1.Type == atom2.Type) ? 0.8 : 0.6;
                        
                        // Semantic similarity (simplified)
                        double semanticScore = CalculateSemanticSimilarity(atom1, atom2);
                        
                        totalCoherence += (languageScore + typeScore + semanticScore) / 3.0;
                        comparisons++;
                    }
                }
                
                if (comparisons > 0)
                {
                    coherenceScores.Add(totalCoherence / comparisons);
                }
            }
            
            return coherenceScores.Any() ? coherenceScores.Average() : 0.0;
        }
        
        /// <summary>
        /// Calculate structural integrity of molecules
        /// </summary>
        private double CalculateStructuralIntegrity()
        {
            if (!_molecules.Any()) return 0.0;
            
            var integrityScores = new List<double>();
            
            foreach (var molecule in _molecules)
            {
                double bondStrength = molecule.Bonds.Any() ? 
                    molecule.Bonds.Average(b => b.Strength) : 0.5;
                
                double atomStability = molecule.Atoms.Any() ? 
                    molecule.Atoms.Average(a => a.Stability) : 0.5;
                
                double molecularStability = molecule.Stability;
                
                // Overall integrity is weighted average
                double integrity = (bondStrength * 0.4 + atomStability * 0.3 + molecularStability * 0.3);
                integrityScores.Add(Math.Max(0.0, Math.Min(1.0, integrity)));
            }
            
            return integrityScores.Any() ? integrityScores.Average() : 0.0;
        }
        
        /// <summary>
        /// Calculate semantic consistency across the corpus
        /// </summary>
        private double CalculateSemanticConsistency()
        {
            if (!_molecules.Any()) return 0.0;
            
            // Group atoms by text to find consistency
            var atomGroups = _molecules.SelectMany(m => m.Atoms)
                                     .GroupBy(a => a.Text.ToLower())
                                     .Where(g => g.Count() > 1);
            
            if (!atomGroups.Any()) return 0.8; // High score if no duplicates
            
            var consistencyScores = new List<double>();
            
            foreach (var group in atomGroups)
            {
                var atoms = group.ToList();
                double totalConsistency = 0.0;
                int comparisons = 0;
                
                for (int i = 0; i < atoms.Count; i++)
                {
                    for (int j = i + 1; j < atoms.Count; j++)
                    {
                        var atom1 = atoms[i];
                        var atom2 = atoms[j];
                        
                        // Calculate consistency based on properties
                        double languageConsistency = (atom1.Language == atom2.Language) ? 1.0 : 0.0;
                        double typeConsistency = (atom1.Type == atom2.Type) ? 1.0 : 0.5;
                        double propertyConsistency = CalculatePropertyConsistency(atom1, atom2);
                        
                        totalConsistency += (languageConsistency + typeConsistency + propertyConsistency) / 3.0;
                        comparisons++;
                    }
                }
                
                if (comparisons > 0)
                {
                    consistencyScores.Add(totalConsistency / comparisons);
                }
            }
            
            return consistencyScores.Any() ? consistencyScores.Average() : 0.0;
        }
        
        /// <summary>
        /// Calculate semantic similarity between two atoms
        /// </summary>
        private double CalculateSemanticSimilarity(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            if (string.IsNullOrEmpty(atom1.Text) || string.IsNullOrEmpty(atom2.Text))
                return 0.0;
            
            // Simple character-based similarity
            string text1 = atom1.Text.ToLower();
            string text2 = atom2.Text.ToLower();
            
            if (text1 == text2) return 1.0;
            
            // Calculate Levenshtein distance (simplified)
            int maxLength = Math.Max(text1.Length, text2.Length);
            if (maxLength == 0) return 1.0;
            
            int distance = CalculateLevenshteinDistance(text1, text2);
            return 1.0 - (double)distance / maxLength;
        }
        
        /// <summary>
        /// Calculate property consistency between two atoms
        /// </summary>
        private double CalculatePropertyConsistency(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            double massConsistency = 1.0 - Math.Abs(atom1.Mass - atom2.Mass) / Math.Max(atom1.Mass, atom2.Mass);
            double energyConsistency = 1.0 - Math.Abs(atom1.Energy - atom2.Energy) / Math.Max(atom1.Energy, atom2.Energy);
            double chargeConsistency = 1.0 - Math.Abs(atom1.Charge - atom2.Charge) / Math.Max(Math.Abs(atom1.Charge), Math.Abs(atom2.Charge));
            
            return (massConsistency + energyConsistency + chargeConsistency) / 3.0;
        }
        
        /// <summary>
        /// Calculate simplified Levenshtein distance
        /// </summary>
        private int CalculateLevenshteinDistance(string s1, string s2)
        {
            int[,] matrix = new int[s1.Length + 1, s2.Length + 1];
            
            for (int i = 0; i <= s1.Length; i++)
                matrix[i, 0] = i;
            
            for (int j = 0; j <= s2.Length; j++)
                matrix[0, j] = j;
            
            for (int i = 1; i <= s1.Length; i++)
            {
                for (int j = 1; j <= s2.Length; j++)
                {
                    int cost = (s1[i - 1] == s2[j - 1]) ? 0 : 1;
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }
            
            return matrix[s1.Length, s2.Length];
        }
        
        /// <summary>
        /// Get language distribution
        /// </summary>
        public Dictionary<Language, int> GetLanguageDistribution()
        {
            lock (_lockObject)
            {
                return _molecules.GroupBy(m => m.Language)
                               .ToDictionary(g => g.Key, g => g.Count());
            }
        }
        
        /// <summary>
        /// Get atom type distribution
        /// </summary>
        public Dictionary<AtomType, int> GetAtomTypeDistribution()
        {
            lock (_lockObject)
            {
                var atomTypes = _molecules.SelectMany(m => m.Atoms);
                return atomTypes.GroupBy(a => a.Type)
                              .ToDictionary(g => g.Key, g => g.Count());
            }
        }
        
        /// <summary>
        /// Get lexicon entry
        /// </summary>
        public Utils.LexiconEntry GetLexiconEntry(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            
            lock (_lockObject)
            {
                string key = token.ToLower();
                return _lexicon.ContainsKey(key) ? _lexicon[key] : null;
            }
        }
        
        /// <summary>
        /// Check if lexicon has entry
        /// </summary>
        public bool HasEntry(string token)
        {
            if (string.IsNullOrEmpty(token)) return false;
            
            lock (_lockObject)
            {
                string key = token.ToLower();
                return _lexicon.ContainsKey(key);
            }
        }
        
        /// <summary>
        /// Get total words in lexicon
        /// </summary>
        public int GetTotalWords()
        {
            lock (_lockObject)
            {
                return _lexicon.Count;
            }
        }
        
        /// <summary>
        /// Get top words by frequency
        /// </summary>
        public List<Utils.LexiconEntry> GetTopWords(int count = 10)
        {
            lock (_lockObject)
            {
                return _lexicon.Values.OrderByDescending(e => e.Frequency).Take(count).ToList();
            }
        }
        
        /// <summary>
        /// Add lexicon entry
        /// </summary>
        public bool AddLexiconEntry(Utils.LexiconEntry entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Token))
            {
                _logger.LogWarning("CorpusManager", "Cannot add null or empty lexicon entry");
                return false;
            }
            
            try
            {
                lock (_lockObject)
                {
                    string key = entry.Token.ToLower();
                    bool isNew = !_lexicon.ContainsKey(key);
                    
                    _lexicon[key] = entry;
                    
                    bool saved = _fileManager.SaveLexicon(_lexicon);
                    if (saved)
                    {
                        _logger.LogInformation("CorpusManager", $"Added lexicon entry: {entry.Token}");
                        
                        // Raise event
                        LexiconUpdated?.Invoke(this, new LexiconUpdatedEventArgs
                        {
                            AddedCount = isNew ? 1 : 0,
                            UpdatedCount = isNew ? 0 : 1,
                            TotalCount = _lexicon.Count,
                            Operation = isNew ? "Add" : "Update"
                        });
                        
                        return true;
                    }
                    else
                    {
                        _logger.LogError("CorpusManager", "Failed to save lexicon entry");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to add lexicon entry", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Remove lexicon entry
        /// </summary>
        public bool RemoveLexiconEntry(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("CorpusManager", "Cannot remove null or empty token");
                return false;
            }
            
            try
            {
                lock (_lockObject)
                {
                    string key = token.ToLower();
                    bool removed = _lexicon.Remove(key);
                    
                    if (removed)
                    {
                        bool saved = _fileManager.SaveLexicon(_lexicon);
                        if (saved)
                        {
                            _logger.LogInformation("CorpusManager", $"Removed lexicon entry: {token}");
                            
                            // Raise event
                            LexiconUpdated?.Invoke(this, new LexiconUpdatedEventArgs
                            {
                                RemovedCount = 1,
                                TotalCount = _lexicon.Count,
                                Operation = "Remove"
                            });
                            
                            return true;
                        }
                        else
                        {
                            _logger.LogError("CorpusManager", "Failed to save lexicon after removal");
                            return false;
                        }
                    }
                    else
                    {
                        _logger.LogWarning("CorpusManager", $"Lexicon entry not found: {token}");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to remove lexicon entry", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Clear lexicon
        /// </summary>
        public bool ClearLexicon()
        {
            try
            {
                lock (_lockObject)
                {
                    int count = _lexicon.Count;
                    _lexicon.Clear();
                    
                    bool saved = _fileManager.SaveLexicon(_lexicon);
                    if (saved)
                    {
                        _logger.LogInformation("CorpusManager", $"Cleared lexicon ({count} entries)");
                        
                        // Raise event
                        LexiconUpdated?.Invoke(this, new LexiconUpdatedEventArgs
                        {
                            RemovedCount = count,
                            TotalCount = 0,
                            Operation = "Clear"
                        });
                        
                        return true;
                    }
                    else
                    {
                        _logger.LogError("CorpusManager", "Failed to save cleared lexicon");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("CorpusManager", "Failed to clear lexicon", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Get corpus statistics
        /// </summary>
        public CorpusStatistics GetStatistics()
        {
            lock (_lockObject)
            {
                return new CorpusStatistics
                {
                    TotalMolecules = _molecules.Count,
                    TotalAtoms = _molecules.Sum(m => m.Atoms.Count),
                    TotalBonds = _molecules.Sum(m => m.Bonds.Count),
                    TotalLexiconEntries = _lexicon.Count,
                    AverageStability = GetAverageStability(),
                    AverageGoldenRatio = GetAverageGoldenRatio(),
                    ModelAccuracy = GetModelAccuracy(),
                    LanguageDistribution = GetLanguageDistribution(),
                    AtomTypeDistribution = GetAtomTypeDistribution(),
                    MoleculeTypeDistribution = _molecules.GroupBy(m => m.Type)
                                                     .ToDictionary(g => g.Key, g => g.Count()),
                    OldestMolecule = _molecules.Any() ? _molecules.Min(m => m.CreatedAt) : (DateTime?)null,
                    NewestMolecule = _molecules.Any() ? _molecules.Max(m => m.CreatedAt) : (DateTime?)null,
                    TotalTrainingDataSize = _fileManager.GetFileSize("training_data.bin", "TrainingData"),
                    TotalLexiconSize = _fileManager.GetFileSize("lexicon.bin", "Lexicon")
                };
            }
        }
    }
    
    /// <summary>
    /// Event arguments for corpus updates
    /// </summary>
    public class CorpusUpdatedEventArgs : EventArgs
    {
        public int AddedCount { get; set; }
        public int RemovedCount { get; set; }
        public int UpdatedCount { get; set; }
        public int TotalCount { get; set; }
        public string Operation { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
    
    /// <summary>
    /// Event arguments for lexicon updates
    /// </summary>
    public class LexiconUpdatedEventArgs : EventArgs
    {
        public int AddedCount { get; set; }
        public int RemovedCount { get; set; }
        public int UpdatedCount { get; set; }
        public int TotalCount { get; set; }
        public string Operation { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
    
    /// <summary>
    /// Corpus statistics
    /// </summary>
    public class CorpusStatistics
    {
        public int TotalMolecules { get; set; }
        public int TotalAtoms { get; set; }
        public int TotalBonds { get; set; }
        public int TotalLexiconEntries { get; set; }
        public double AverageStability { get; set; }
        public double AverageGoldenRatio { get; set; }
        public double ModelAccuracy { get; set; }
        public Dictionary<Language, int> LanguageDistribution { get; set; } = new Dictionary<Language, int>();
        public Dictionary<AtomType, int> AtomTypeDistribution { get; set; } = new Dictionary<AtomType, int>();
        public Dictionary<MoleculeType, int> MoleculeTypeDistribution { get; set; } = new Dictionary<MoleculeType, int>();
        public DateTime? OldestMolecule { get; set; }
        public DateTime? NewestMolecule { get; set; }
        public long TotalTrainingDataSize { get; set; }
        public long TotalLexiconSize { get; set; }
        
        public TimeSpan? CorpusAge => OldestMolecule.HasValue ? DateTime.Now - OldestMolecule.Value : null;
        public double GetAverageAtomsPerMolecule() => TotalMolecules > 0 ? (double)TotalAtoms / TotalMolecules : 0;
        public double GetAverageBondsPerMolecule() => TotalMolecules > 0 ? (double)TotalBonds / TotalMolecules : 0;
        public long GetTotalDataSize() => TotalTrainingDataSize + TotalLexiconSize;
    }
}