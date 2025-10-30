using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// Converts text into linguistic atoms with physical properties
    /// </summary>
    public class Atomicizer
    {
        private readonly bool _enableQuantumProcessing;
        private readonly bool _enableRelativisticProcessing;
        private readonly bool _enableGoldenRatioOptimization;
        private readonly bool _enableSpellCorrection;
        
        // Settings properties
        private bool _enableDiacriticProcessing = true;
        
        public Atomicizer(
            bool enableQuantumProcessing = true,
            bool enableRelativisticProcessing = true,
            bool enableGoldenRatioOptimization = true,
            bool enableSpellCorrection = true)
        {
            _enableQuantumProcessing = enableQuantumProcessing;
            _enableRelativisticProcessing = enableRelativisticProcessing;
            _enableGoldenRatioOptimization = enableGoldenRatioOptimization;
            _enableSpellCorrection = enableSpellCorrection;
        }
        
        /// <summary>
        /// Enable or disable diacritic processing
        /// تفعيل أو تعطيل معالجة التشكيل
        /// </summary>
        public bool EnableDiacriticProcessing
        {
            get
            {
                return _enableDiacriticProcessing;
            }
            set
            {
                _enableDiacriticProcessing = value;
                Logger.LogInformation("Atomicizer", $"Diacritic processing: {(value ? "enabled" : "disabled")}");
            }
        }
        
        /// <summary>
        /// Convert text to linguistic molecule
        /// </summary>
        public LinguisticMolecule AtomicizeText(string text, MoleculeType moleculeType = MoleculeType.Paragraph)
        {
            if (string.IsNullOrEmpty(text))
                return new LinguisticMolecule();
            
            // Detect language
            Language language = LinguisticModels.DetectLanguage(text);
            
            // Create molecule
            LinguisticMolecule molecule = new LinguisticMolecule(text, moleculeType, language);
            
            // Tokenize text
            var tokens = LinguisticModels.TokenizeText(text);
            
            // Create atoms
            for (int i = 0; i < tokens.Count; i++)
            {
                string token = tokens[i];
                LinguisticAtom atom = CreateAtom(token, i, language);
                molecule.AddAtom(atom);
            }
            
            // Create bonds
            CreateBonds(molecule);
            
            // Apply quantum processing
            if (_enableQuantumProcessing)
                ApplyQuantumProcessing(molecule);
            
            // Apply relativistic processing
            if (_enableRelativisticProcessing)
                ApplyRelativisticProcessing(molecule);
            
            // Apply golden ratio optimization
            if (_enableGoldenRatioOptimization)
                ApplyGoldenRatioOptimization(molecule);
            
            // Calculate final properties
            molecule.CalculateMolecularProperties();
            
            return molecule;
        }
        
        /// <summary>
        /// Create a linguistic atom from text
        /// </summary>
        private LinguisticAtom CreateAtom(string text, int position, Language language)
        {
            // Detect atom type
            AtomType atomType = LinguisticModels.DetectAtomType(text);
            
            // Detect code type if applicable
            CodeType codeType = CodeType.Unknown;
            if (atomType == AtomType.Code)
                codeType = LinguisticModels.DetectCodeType(text);
            
            // Create atom
            LinguisticAtom atom = new LinguisticAtom(text, atomType, language)
            {
                Position = position,
                CodeType = codeType
            };
            
            // Apply spell correction if enabled
            if (_enableSpellCorrection && atomType == AtomType.Word)
            {
                string correctedText = CorrectSpelling(text, language);
                if (correctedText != text)
                {
                    atom.Text = correctedText;
                }
            }
            
            // Extract morphological information
            atom.Morphemes = LinguisticModels.ExtractMorphemes(text, language);
            atom.Stem = LinguisticModels.ExtractStem(text, language);
            atom.Root = LinguisticModels.ExtractRoot(text, language);
            
            // Calculate sense probabilities
            atom.SenseProbabilities = CalculateSenseProbabilities(atom);
            
            // Calculate physical properties
            atom.CalculatePhysicalProperties();
            
            return atom;
        }
        
        /// <summary>
        /// Create bonds between atoms
        /// </summary>
        private void CreateBonds(LinguisticMolecule molecule)
        {
            for (int i = 0; i < molecule.Atoms.Count; i++)
            {
                for (int j = i + 1; j < molecule.Atoms.Count; j++)
                {
                    LinguisticAtom atom1 = molecule.Atoms[i];
                    LinguisticAtom atom2 = molecule.Atoms[j];
                    
                    // Calculate grammatical distance
                    double distance = j - i;
                    
                    // Calculate quantum entanglement
                    double entanglement = QuantumModels.CalculateEntanglement(atom1, atom2);
                    
                    // Determine bond type
                    BondType bondType = DetermineBondType(atom1, atom2, distance);
                    
                    // Create bond
                    LinguisticBond bond = new LinguisticBond
                    {
                        FromAtomIndex = i,
                        ToAtomIndex = j,
                        Distance = distance,
                        Entanglement = entanglement,
                        Type = bondType,
                        Strength = CalculateBondStrength(atom1, atom2, distance)
                    };
                    
                    // Calculate binding energy
                    bond.BindingEnergy = bond.CalculateBindingEnergy(atom1, atom2);
                    
                    molecule.AddBond(bond);
                }
            }
        }
        
        /// <summary>
        /// Determine bond type between atoms
        /// </summary>
        private BondType DetermineBondType(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            // Strong bonds for adjacent atoms
            if (distance <= 1)
                return BondType.Strong;
            
            // Medium bonds for nearby atoms
            else if (distance <= 3)
                return BondType.Medium;
            
            // Weak bonds for distant atoms
            else if (distance <= 6)
                return BondType.Weak;
            
            // Quantum bonds for highly entangled atoms
            else if (atom1.CalculateSimilarity(atom2) > 0.7)
                return BondType.Quantum;
            
            return BondType.Weak;
        }
        
        /// <summary>
        /// Calculate bond strength
        /// </summary>
        private double CalculateBondStrength(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            double strength = 1.0;
            
            // Distance factor
            strength *= Math.Exp(-distance / 5.0);
            
            // Similarity factor
            double similarity = atom1.CalculateSimilarity(atom2);
            strength *= (1.0 + similarity);
            
            // Type compatibility factor
            if (atom1.Type == atom2.Type)
                strength *= 1.2;
            
            // Language compatibility factor
            if (atom1.Language == atom2.Language)
                strength *= 1.1;
            
            return Math.Max(0.1, Math.Min(10.0, strength));
        }
        
        /// <summary>
        /// Apply quantum processing to molecule
        /// </summary>
        private void ApplyQuantumProcessing(LinguisticMolecule molecule)
        {
            foreach (var atom in molecule.Atoms)
            {
                // Calculate quantum uncertainty
                double uncertainty = QuantumModels.CalculateUncertainty(atom);
                
                // If atom has multiple senses and high uncertainty, don't collapse state
                if (atom.SenseProbabilities.Count > 1 && uncertainty > 0.5)
                {
                    atom.IsCollapsed = false;
                }
                else
                {
                    atom.IsCollapsed = true;
                }
                
                // Apply quantum superposition
                if (!atom.IsCollapsed)
                {
                    atom.SenseProbabilities = QuantumModels.CalculateSuperposition(atom);
                }
            }
        }
        
        /// <summary>
        /// Apply relativistic processing to molecule
        /// </summary>
        private void ApplyRelativisticProcessing(LinguisticMolecule molecule)
        {
            // Calculate context length
            int contextLength = molecule.Atoms.Count;
            
            // Apply time dilation
            double timeDilation = RelativisticModels.CalculateTimeDilation(molecule, contextLength);
            
            // Apply length contraction
            double lengthContraction = RelativisticModels.CalculateLengthContraction(molecule, contextLength);
            
            // Calculate spacetime curvature
            double curvature = RelativisticModels.CalculateSpacetimeCurvature(molecule);
            
            // Adjust atom properties based on relativistic effects
            foreach (var atom in molecule.Atoms)
            {
                // Time dilation affects energy
                atom.Energy *= timeDilation;
                
                // Length contraction affects mass
                atom.Mass *= lengthContraction;
                
                // Spacetime curvature affects charge
                atom.Charge *= (1.0 + curvature);
            }
        }
        
        /// <summary>
        /// Apply golden ratio optimization
        /// </summary>
        private void ApplyGoldenRatioOptimization(LinguisticMolecule molecule)
        {
            molecule = GoldenRatioModels.OptimizeForGoldenRatio(molecule);
        }
        
        /// <summary>
        /// Calculate sense probabilities for an atom
        /// </summary>
        private Dictionary<string, double> CalculateSenseProbabilities(LinguisticAtom atom)
        {
            Dictionary<string, double> probabilities = new Dictionary<string, double>();
            
            // Simplified sense calculation based on context
            switch (atom.Type)
            {
                case AtomType.Word:
                    probabilities["literal"] = 0.7;
                    probabilities["metaphorical"] = 0.2;
                    probabilities["contextual"] = 0.1;
                    break;
                    
                case AtomType.Quranic:
                    probabilities["divine"] = 0.8;
                    probabilities["metaphorical"] = 0.15;
                    probabilities["literal"] = 0.05;
                    break;
                    
                case AtomType.Mathematical:
                    probabilities["mathematical"] = 0.9;
                    probabilities["symbolic"] = 0.1;
                    break;
                    
                case AtomType.Code:
                    probabilities["programming"] = 0.85;
                    probabilities["logical"] = 0.15;
                    break;
                    
                default:
                    probabilities["literal"] = 1.0;
                    break;
            }
            
            return probabilities;
        }
        
        /// <summary>
        /// Correct spelling (simplified implementation)
        /// </summary>
        private string CorrectSpelling(string text, Language language)
        {
            // This is a simplified implementation
            // In a real system, you would use a comprehensive spell checker
            
            if (language == Language.English)
            {
                // Simple English corrections
                if (text.EndsWith("ies", StringComparison.OrdinalIgnoreCase))
                    return text.Substring(0, text.Length - 3) + "y";
                if (text.EndsWith("ied", StringComparison.OrdinalIgnoreCase))
                    return text.Substring(0, text.Length - 3) + "y";
            }
            else if (language == Language.Arabic)
            {
                // Simple Arabic corrections would go here
                // This would require Arabic-specific rules
            }
            
            return text;
        }
        
        /// <summary>
        /// Atomicize multiple texts
        /// </summary>
        public List<LinguisticMolecule> AtomicizeTexts(List<string> texts)
        {
            List<LinguisticMolecule> molecules = new List<LinguisticMolecule>();
            
            foreach (string text in texts)
            {
                if (!string.IsNullOrEmpty(text))
                {
                    LinguisticMolecule molecule = AtomicizeText(text);
                    molecules.Add(molecule);
                }
            }
            
            return molecules;
        }
        
        /// <summary>
        /// Atomicize text by sentences
        /// </summary>
        public List<LinguisticMolecule> AtomicizeBySentences(string text)
        {
            List<LinguisticMolecule> molecules = new List<LinguisticMolecule>();
            
            if (string.IsNullOrEmpty(text)) return molecules;
            
            var boundaries = LinguisticModels.DetectSentenceBoundaries(text);
            int start = 0;
            
            foreach (int boundary in boundaries)
            {
                string sentence = text.Substring(start, boundary - start).Trim();
                if (!string.IsNullOrEmpty(sentence))
                {
                    LinguisticMolecule molecule = AtomicizeText(sentence, MoleculeType.Sentence);
                    molecules.Add(molecule);
                }
                start = boundary;
            }
            
            return molecules;
        }
        
        /// <summary>
        /// Atomicize text by paragraphs
        /// </summary>
        public List<LinguisticMolecule> AtomicizeByParagraphs(string text)
        {
            List<LinguisticMolecule> molecules = new List<LinguisticMolecule>();
            
            if (string.IsNullOrEmpty(text)) return molecules;
            
            var boundaries = LinguisticModels.DetectParagraphBoundaries(text);
            int start = 0;
            
            foreach (int boundary in boundaries)
            {
                string paragraph = text.Substring(start, boundary - start).Trim();
                if (!string.IsNullOrEmpty(paragraph))
                {
                    LinguisticMolecule molecule = AtomicizeText(paragraph, MoleculeType.Paragraph);
                    molecules.Add(molecule);
                }
                start = boundary;
            }
            
            // Add remaining text
            if (start < text.Length)
            {
                string remaining = text.Substring(start).Trim();
                if (!string.IsNullOrEmpty(remaining))
                {
                    LinguisticMolecule molecule = AtomicizeText(remaining, MoleculeType.Paragraph);
                    molecules.Add(molecule);
                }
            }
            
            return molecules;
        }
        
        /// <summary>
        /// Create a single molecule from text
        /// </summary>
        public LinguisticMolecule CreateMolecule(string text)
        {
            return AtomicizeText(text);
        }
        
        /// <summary>
        /// Create multiple molecules from text
        /// </summary>
        public List<LinguisticMolecule> CreateMultipleMolecules(string text)
        {
            return AtomicizeBySentences(text);
        }
        
        /// <summary>
        /// Reset atomicizer state
        /// إعادة تعيين حالة الذري
        /// </summary>
        public void Reset()
        {
            try
            {
                // Reset any internal state if needed
                Logger.LogInformation("Atomicizer", "Atomicizer reset successfully");
            }
            catch (Exception ex)
            {
                Logger.LogError("Atomicizer", $"Failed to reset atomicizer: {ex.Message}", ex);
            }
        }
    }
}