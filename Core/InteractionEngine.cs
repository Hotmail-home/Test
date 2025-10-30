using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// Engine for processing interactions between linguistic atoms and molecules
    /// </summary>
    public class InteractionEngine
    {
        private readonly Atomicizer _atomicizer;
        private double _interactionThreshold;
        private int _maxInteractionDistance;
        
        public InteractionEngine(Atomicizer atomicizer, double interactionThreshold = 0.3, int maxInteractionDistance = 10)
        {
            _atomicizer = atomicizer;
            _interactionThreshold = interactionThreshold;
            _maxInteractionDistance = maxInteractionDistance;
        }
        
        /// <summary>
        /// Calculate interaction between two molecules
        /// </summary>
        public InteractionResult CalculateInteraction(LinguisticMolecule molecule1, LinguisticMolecule molecule2)
        {
            if (molecule1 == null || molecule2 == null)
                return new InteractionResult { Strength = 0.0, Type = InteractionType.None };
            
            double totalStrength = 0.0;
            List<AtomInteraction> atomInteractions = new List<AtomInteraction>();
            
            // Calculate atom-to-atom interactions
            foreach (var atom1 in molecule1.Atoms)
            {
                foreach (var atom2 in molecule2.Atoms)
                {
                    AtomInteraction interaction = CalculateAtomInteraction(atom1, atom2);
                    if (interaction.Strength >= _interactionThreshold)
                    {
                        atomInteractions.Add(interaction);
                        totalStrength += interaction.Strength;
                    }
                }
            }
            
            // Normalize strength
            totalStrength = totalStrength / Math.Max(1, molecule1.Atoms.Count * molecule2.Atoms.Count);
            
            // Determine interaction type
            InteractionType type = DetermineInteractionType(totalStrength, atomInteractions);
            
            return new InteractionResult
            {
                Strength = totalStrength,
                Type = type,
                AtomInteractions = atomInteractions,
                Confidence = CalculateInteractionConfidence(atomInteractions)
            };
        }
        
        /// <summary>
        /// Calculate interaction between two atoms
        /// </summary>
        private AtomInteraction CalculateAtomInteraction(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            double strength = 0.0;
            
            // Semantic similarity
            double semanticSimilarity = atom1.CalculateSimilarity(atom2);
            strength += semanticSimilarity * 0.4;
            
            // Physical interaction
            double physicalInteraction = CalculatePhysicalInteraction(atom1, atom2);
            strength += physicalInteraction * 0.3;
            
            // Quantum entanglement
            double entanglement = QuantumModels.CalculateEntanglement(atom1, atom2);
            strength += entanglement * 0.2;
            
            // Language compatibility
            double languageCompatibility = atom1.Language == atom2.Language ? 1.0 : 0.5;
            strength += languageCompatibility * 0.1;
            
            return new AtomInteraction
            {
                Atom1 = atom1,
                Atom2 = atom2,
                Strength = Math.Max(0.0, Math.Min(1.0, strength)),
                Type = DetermineAtomInteractionType(strength)
            };
        }
        
        /// <summary>
        /// Calculate physical interaction between atoms
        /// </summary>
        private double CalculatePhysicalInteraction(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            double distance = Math.Abs(atom1.Position - atom2.Position);
            if (distance > _maxInteractionDistance) return 0.0;
            
            // Calculate total force
            double force = PhysicalModels.CalculateTotalForce(atom1, atom2, distance);
            
            // Normalize force
            return Math.Min(1.0, force / 100.0);
        }
        
        /// <summary>
        /// Determine interaction type
        /// </summary>
        private InteractionType DetermineInteractionType(double strength, List<AtomInteraction> atomInteractions)
        {
            if (strength < 0.1) return InteractionType.None;
            if (strength < 0.3) return InteractionType.Weak;
            if (strength < 0.6) return InteractionType.Medium;
            if (strength < 0.8) return InteractionType.Strong;
            
            // Check for special interaction types
            if (atomInteractions.Any(ai => ai.Type == AtomInteractionType.Quantum))
                return InteractionType.Quantum;
            
            if (atomInteractions.Any(ai => ai.Atom1.Type == AtomType.Quranic || ai.Atom2.Type == AtomType.Quranic))
                return InteractionType.Divine;
            
            return InteractionType.VeryStrong;
        }
        
        /// <summary>
        /// Determine atom interaction type
        /// </summary>
        private AtomInteractionType DetermineAtomInteractionType(double strength)
        {
            if (strength < 0.3) return AtomInteractionType.Weak;
            if (strength < 0.6) return AtomInteractionType.Medium;
            if (strength < 0.8) return AtomInteractionType.Strong;
            return AtomInteractionType.Quantum;
        }
        
        /// <summary>
        /// Calculate interaction confidence
        /// </summary>
        private double CalculateInteractionConfidence(List<AtomInteraction> interactions)
        {
            if (!interactions.Any()) return 0.0;
            
            double avgStrength = interactions.Average(i => i.Strength);
            double consistency = CalculateInteractionConsistency(interactions);
            
            return (avgStrength + consistency) / 2.0;
        }
        
        /// <summary>
        /// Calculate interaction consistency
        /// </summary>
        private double CalculateInteractionConsistency(List<AtomInteraction> interactions)
        {
            if (interactions.Count < 2) return 1.0;
            
            double avgStrength = interactions.Average(i => i.Strength);
            double variance = interactions.Average(i => Math.Pow(i.Strength - avgStrength, 2));
            double standardDeviation = Math.Sqrt(variance);
            
            // Lower variance means higher consistency
            return Math.Max(0.0, 1.0 - standardDeviation);
        }
        
        /// <summary>
        /// Find similar molecules in a corpus
        /// </summary>
        public List<SimilarMolecule> FindSimilarMolecules(LinguisticMolecule target, List<LinguisticMolecule> corpus, double threshold = 0.3)
        {
            List<SimilarMolecule> similarMolecules = new List<SimilarMolecule>();
            
            foreach (var molecule in corpus)
            {
                if (molecule == target) continue;
                
                InteractionResult interaction = CalculateInteraction(target, molecule);
                if (interaction.Strength >= threshold)
                {
                    similarMolecules.Add(new SimilarMolecule
                    {
                        Molecule = molecule,
                        Similarity = interaction.Strength,
                        InteractionType = interaction.Type,
                        Confidence = interaction.Confidence
                    });
                }
            }
            
            return similarMolecules.OrderByDescending(m => m.Similarity).ToList();
        }
        
        /// <summary>
        /// Cluster molecules based on interactions
        /// </summary>
        public List<MoleculeCluster> ClusterMolecules(List<LinguisticMolecule> molecules, double threshold = 0.4)
        {
            List<MoleculeCluster> clusters = new List<MoleculeCluster>();
            List<LinguisticMolecule> unclustered = new List<LinguisticMolecule>(molecules);
            
            while (unclustered.Any())
            {
                // Start a new cluster with the first unclustered molecule
                LinguisticMolecule seed = unclustered.First();
                MoleculeCluster cluster = new MoleculeCluster { CenterMolecule = seed };
                cluster.Molecules.Add(seed);
                unclustered.Remove(seed);
                
                // Find similar molecules
                List<SimilarMolecule> similar = FindSimilarMolecules(seed, unclustered, threshold);
                
                foreach (var sim in similar)
                {
                    cluster.Molecules.Add(sim.Molecule);
                    unclustered.Remove(sim.Molecule);
                }
                
                clusters.Add(cluster);
            }
            
            return clusters;
        }
        
        /// <summary>
        /// Analyze molecule relationships
        /// </summary>
        public RelationshipAnalysis AnalyzeRelationships(LinguisticMolecule molecule, List<LinguisticMolecule> corpus)
        {
            List<SimilarMolecule> similar = FindSimilarMolecules(molecule, corpus, 0.1);
            
            // Calculate relationship statistics
            double avgSimilarity = similar.Any() ? similar.Average(s => s.Similarity) : 0.0;
            double maxSimilarity = similar.Any() ? similar.Max(s => s.Similarity) : 0.0;
            int strongRelationships = similar.Count(s => s.Similarity > 0.6);
            int mediumRelationships = similar.Count(s => s.Similarity > 0.3 && s.Similarity <= 0.6);
            int weakRelationships = similar.Count(s => s.Similarity <= 0.3);
            
            // Analyze interaction types
            var interactionTypes = similar.GroupBy(s => s.InteractionType)
                                        .ToDictionary(g => g.Key, g => g.Count());
            
            return new RelationshipAnalysis
            {
                TotalRelationships = similar.Count,
                AverageSimilarity = avgSimilarity,
                MaxSimilarity = maxSimilarity,
                StrongRelationships = strongRelationships,
                MediumRelationships = mediumRelationships,
                WeakRelationships = weakRelationships,
                InteractionTypeDistribution = interactionTypes,
                MostSimilarMolecules = similar.Take(5).ToList()
            };
        }
        
        /// <summary>
        /// Predict missing atoms in a molecule
        /// </summary>
        public List<LinguisticAtom> PredictMissingAtoms(LinguisticMolecule molecule, List<LinguisticMolecule> corpus)
        {
            List<LinguisticAtom> predictedAtoms = new List<LinguisticAtom>();
            
            // Find similar molecules
            List<SimilarMolecule> similar = FindSimilarMolecules(molecule, corpus, 0.4);
            
            if (!similar.Any()) return predictedAtoms;
            
            // Analyze common atoms in similar molecules
            Dictionary<string, int> atomFrequency = new Dictionary<string, int>();
            
            foreach (var sim in similar.Take(10)) // Take top 10 similar molecules
            {
                foreach (var atom in sim.Molecule.Atoms)
                {
                    if (!molecule.Atoms.Any(a => a.Text == atom.Text))
                    {
                        if (atomFrequency.ContainsKey(atom.Text))
                            atomFrequency[atom.Text]++;
                        else
                            atomFrequency[atom.Text] = 1;
                    }
                }
            }
            
            // Predict most frequent missing atoms
            var topMissing = atomFrequency.OrderByDescending(kvp => kvp.Value)
                                         .Take(5)
                                         .Select(kvp => kvp.Key);
            
            foreach (var atomText in topMissing)
            {
                // Create predicted atom based on corpus patterns
                var similarAtoms = similar.SelectMany(s => s.Molecule.Atoms)
                                         .Where(a => a.Text == atomText)
                                         .ToList();
                
                if (similarAtoms.Any())
                {
                    var avgAtom = CreateAverageAtom(similarAtoms);
                    predictedAtoms.Add(avgAtom);
                }
            }
            
            return predictedAtoms;
        }
        
        /// <summary>
        /// Create average atom from list of similar atoms
        /// </summary>
        private LinguisticAtom CreateAverageAtom(List<LinguisticAtom> atoms)
        {
            if (!atoms.Any()) return null;
            
            return new LinguisticAtom
            {
                Text = atoms.First().Text,
                Type = atoms.GroupBy(a => a.Type).OrderByDescending(g => g.Count()).First().Key,
                Language = atoms.GroupBy(a => a.Language).OrderByDescending(g => g.Count()).First().Key,
                Charge = atoms.Average(a => a.Charge),
                Mass = atoms.Average(a => a.Mass),
                Energy = atoms.Average(a => a.Energy),
                Spin = atoms.Average(a => a.Spin),
                Entropy = atoms.Average(a => a.Entropy),
                Frequency = atoms.Average(a => a.Frequency)
            };
        }
        
        /// <summary>
        /// Fragment molecule into smaller components
        /// </summary>
        public List<LinguisticMolecule> FragmentMolecule(LinguisticMolecule molecule, int maxFragmentSize = 10)
        {
            List<LinguisticMolecule> fragments = new List<LinguisticMolecule>();
            
            if (molecule.Atoms.Count <= maxFragmentSize)
            {
                fragments.Add(molecule);
                return fragments;
            }
            
            // Find weak bonds to break
            var weakBonds = molecule.Bonds.Where(b => b.Type == BondType.Weak && b.Strength < 0.5)
                                         .OrderBy(b => b.Strength)
                                         .ToList();
            
            if (!weakBonds.Any())
            {
                // If no weak bonds, split by position
                for (int i = 0; i < molecule.Atoms.Count; i += maxFragmentSize)
                {
                    var fragmentAtoms = molecule.Atoms.Skip(i).Take(maxFragmentSize).ToList();
                    var fragment = CreateFragment(fragmentAtoms, molecule.Type, molecule.Language);
                    fragments.Add(fragment);
                }
            }
            else
            {
                // Split at weak bonds
                var groups = GroupAtomsByWeakBonds(molecule.Atoms, weakBonds);
                
                foreach (var group in groups)
                {
                    if (group.Count <= maxFragmentSize)
                    {
                        var fragment = CreateFragment(group, molecule.Type, molecule.Language);
                        fragments.Add(fragment);
                    }
                    else
                    {
                        // Further split large groups
                        for (int i = 0; i < group.Count; i += maxFragmentSize)
                        {
                            var fragmentAtoms = group.Skip(i).Take(maxFragmentSize).ToList();
                            var fragment = CreateFragment(fragmentAtoms, molecule.Type, molecule.Language);
                            fragments.Add(fragment);
                        }
                    }
                }
            }
            
            return fragments;
        }
        
        /// <summary>
        /// Group atoms by weak bonds
        /// </summary>
        private List<List<LinguisticAtom>> GroupAtomsByWeakBonds(List<LinguisticAtom> atoms, List<LinguisticBond> weakBonds)
        {
            List<List<LinguisticAtom>> groups = new List<List<LinguisticAtom>>();
            List<LinguisticAtom> ungrouped = new List<LinguisticAtom>(atoms);
            
            while (ungrouped.Any())
            {
                List<LinguisticAtom> group = new List<LinguisticAtom> { ungrouped.First() };
                ungrouped.RemoveAt(0);
                
                bool addedToGroup;
                do
                {
                    addedToGroup = false;
                    List<LinguisticAtom> toAdd = new List<LinguisticAtom>();
                    
                    foreach (var atom in ungrouped)
                    {
                        bool isConnected = false;
                        
                        foreach (var groupAtom in group)
                        {
                            int atomIndex = atoms.IndexOf(atom);
                            int groupAtomIndex = atoms.IndexOf(groupAtom);
                            
                            if (weakBonds.Any(b => 
                                (b.FromAtomIndex == atomIndex && b.ToAtomIndex == groupAtomIndex) ||
                                (b.FromAtomIndex == groupAtomIndex && b.ToAtomIndex == atomIndex)))
                            {
                                isConnected = true;
                                break;
                            }
                        }
                        
                        if (isConnected)
                        {
                            toAdd.Add(atom);
                            addedToGroup = true;
                        }
                    }
                    
                    foreach (var atom in toAdd)
                    {
                        group.Add(atom);
                        ungrouped.Remove(atom);
                    }
                } while (addedToGroup);
                
                groups.Add(group);
            }
            
            return groups;
        }
        
        /// <summary>
        /// Create fragment from atoms
        /// </summary>
        private LinguisticMolecule CreateFragment(List<LinguisticAtom> atoms, MoleculeType type, Language language)
        {
            LinguisticMolecule fragment = new LinguisticMolecule
            {
                Type = type,
                Language = language,
                Atoms = new List<LinguisticAtom>(atoms)
            };
            
            // Create bonds within fragment
            for (int i = 0; i < atoms.Count; i++)
            {
                for (int j = i + 1; j < atoms.Count; j++)
                {
                    LinguisticAtom atom1 = atoms[i];
                    LinguisticAtom atom2 = atoms[j];
                    
                    double distance = Math.Abs(j - i);
                    double entanglement = QuantumModels.CalculateEntanglement(atom1, atom2);
                    BondType bondType = DetermineBondType(atom1, atom2, distance);
                    
                    LinguisticBond bond = new LinguisticBond
                    {
                        FromAtomIndex = i,
                        ToAtomIndex = j,
                        Distance = distance,
                        Entanglement = entanglement,
                        Type = bondType,
                        Strength = CalculateBondStrength(atom1, atom2, distance)
                    };
                    
                    bond.BindingEnergy = bond.CalculateBindingEnergy(atom1, atom2);
                    fragment.Bonds.Add(bond);
                }
            }
            
            fragment.CalculateMolecularProperties();
            return fragment;
        }
        
        /// <summary>
        /// Determine bond type (duplicate from Atomicizer for internal use)
        /// </summary>
        private BondType DetermineBondType(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            if (distance <= 1) return BondType.Strong;
            if (distance <= 3) return BondType.Medium;
            if (distance <= 6) return BondType.Weak;
            if (atom1.CalculateSimilarity(atom2) > 0.7) return BondType.Quantum;
            return BondType.Weak;
        }
        
        /// <summary>
        /// Calculate bond strength (duplicate from Atomicizer for internal use)
        /// </summary>
        private double CalculateBondStrength(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            double strength = 1.0;
            strength *= Math.Exp(-distance / 5.0);
            strength *= (1.0 + atom1.CalculateSimilarity(atom2));
            if (atom1.Type == atom2.Type) strength *= 1.2;
            if (atom1.Language == atom2.Language) strength *= 1.1;
            return Math.Max(0.1, Math.Min(10.0, strength));
        }
        
        /// <summary>
        /// Train the interaction engine with new data
        /// </summary>
        public bool TrainInteractions(List<LinguisticMolecule> trainingData)
        {
            try
            {
                if (trainingData == null || !trainingData.Any()) return false;
                
                // Train by analyzing interaction patterns
                foreach (var molecule in trainingData)
                {
                    // Analyze internal interactions
                    for (int i = 0; i < molecule.Atoms.Count; i++)
                    {
                        for (int j = i + 1; j < molecule.Atoms.Count; j++)
                        {
                            var atom1 = molecule.Atoms[i];
                            var atom2 = molecule.Atoms[j];
                            var interaction = CalculateAtomInteraction(atom1, atom2);
                            
                            // Update interaction threshold based on real data
                            if (interaction.Strength > 0)
                            {
                                _interactionThreshold = (_interactionThreshold * 0.95) + (interaction.Strength * 0.05);
                            }
                        }
                    }
                    
                    // Analyze molecule bonds
                    foreach (var bond in molecule.Bonds)
                    {
                        if (bond.Atom1 != null && bond.Atom2 != null)
                        {
                            var atomInteraction = CalculateAtomInteraction(bond.Atom1, bond.Atom2);
                            bond.Strength = Math.Max(0.1, Math.Min(1.0, atomInteraction.Strength));
                        }
                    }
                }
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        /// <summary>
        /// Train interactions with a new molecule
        /// </summary>
        public async Task<bool> TrainInteractions(LinguisticMolecule molecule)
        {
            try
            {
                if (molecule == null) return false;
                
                await Task.Run(() => {
                    // Train by analyzing internal patterns
                    var atomCount = molecule.Atoms.Count;
                    if (atomCount > 0)
                    {
                        // Calculate actual interaction statistics
                        var totalInteractions = 0.0;
                        var strongInteractions = 0;
                        
                        for (int i = 0; i < molecule.Atoms.Count; i++)
                        {
                            for (int j = i + 1; j < molecule.Atoms.Count; j++)
                            {
                                var interaction = CalculateAtomInteraction(molecule.Atoms[i], molecule.Atoms[j]);
                                totalInteractions += interaction.Strength;
                                if (interaction.Strength > 0.6) strongInteractions++;
                            }
                        }
                        
                        // Adjust interaction threshold based on actual molecule complexity
                        var avgInteraction = totalInteractions / (atomCount * (atomCount - 1) / 2.0);
                        _interactionThreshold = Math.Max(0.1, Math.Min(0.8, avgInteraction * 0.8));
                        
                        // Update max interaction distance based on atom distribution
                        if (molecule.Atoms.Any(a => a.Position > 0))
                        {
                            var maxPosition = molecule.Atoms.Max(a => Math.Abs(a.Position));
                            _maxInteractionDistance = Math.Max(5, Math.Min(50, (int)(maxPosition * 2)));
                        }
                    }
                });
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        /// <summary>
        /// Reset interaction engine state
        /// إعادة تعيين حالة محرك التفاعل
        /// </summary>
        public void Reset()
        {
            try
            {
                // Reset interaction threshold to default
                _interactionThreshold = 0.3;
                
                // Reset max interaction distance to default
                _maxInteractionDistance = 10;
                
                Logger.LogInformation("InteractionEngine", "Interaction Engine reset successfully");
            }
            catch (Exception ex)
            {
                Logger.LogError("InteractionEngine", $"Failed to reset interaction engine: {ex.Message}", ex);
            }
        }
    }
    
    /// <summary>
    /// Result of interaction between molecules
    /// </summary>
    public class InteractionResult
    {
        public double Strength { get; set; }
        public InteractionType Type { get; set; }
        public List<AtomInteraction> AtomInteractions { get; set; } = new List<AtomInteraction>();
        public double Confidence { get; set; }
    }
    
    /// <summary>
    /// Interaction between two atoms
    /// </summary>
    public class AtomInteraction
    {
        public LinguisticAtom Atom1 { get; set; }
        public LinguisticAtom Atom2 { get; set; }
        public double Strength { get; set; }
        public AtomInteractionType Type { get; set; }
    }
    
    /// <summary>
    /// Similar molecule information
    /// </summary>
    public class SimilarMolecule
    {
        public LinguisticMolecule Molecule { get; set; }
        public double Similarity { get; set; }
        public InteractionType InteractionType { get; set; }
        public double Confidence { get; set; }
    }
    
    /// <summary>
    /// Cluster of similar molecules
    /// </summary>
    public class MoleculeCluster
    {
        public LinguisticMolecule CenterMolecule { get; set; }
        public List<LinguisticMolecule> Molecules { get; set; } = new List<LinguisticMolecule>();
        public double AverageSimilarity { get; set; }
        public int Size => Molecules.Count;
    }
    
    /// <summary>
    /// Analysis of molecule relationships
    /// </summary>
    public class RelationshipAnalysis
    {
        public int TotalRelationships { get; set; }
        public double AverageSimilarity { get; set; }
        public double MaxSimilarity { get; set; }
        public int StrongRelationships { get; set; }
        public int MediumRelationships { get; set; }
        public int WeakRelationships { get; set; }
        public Dictionary<InteractionType, int> InteractionTypeDistribution { get; set; } = new Dictionary<InteractionType, int>();
        public List<SimilarMolecule> MostSimilarMolecules { get; set; } = new List<SimilarMolecule>();
    }
    
    /// <summary>
    /// Types of interactions
    /// </summary>
    public enum InteractionType
    {
        None,
        Weak,
        Medium,
        Strong,
        VeryStrong,
        Quantum,
        Divine
    }
    
    /// <summary>
    /// Types of atom interactions
    /// </summary>
    public enum AtomInteractionType
    {
        Weak,
        Medium,
        Strong,
        Quantum
    }
}