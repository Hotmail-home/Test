using System;
using System.Collections.Generic;
using System.Linq;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// Golden ratio balancer for linguistic harmony
    /// </summary>
    public class GoldenRatioBalancer
    {
        private readonly double _targetRatio;
        private readonly double _tolerance;
        private readonly bool _enableOptimization;
        private readonly int _maxIterations;

        public GoldenRatioBalancer(
            double targetRatio = GoldenRatioModels.Phi,
            double tolerance = 0.1,
            bool enableOptimization = true,
            int maxIterations = 100)
        {
            _targetRatio = targetRatio;
            _tolerance = tolerance;
            _enableOptimization = enableOptimization;
            _maxIterations = maxIterations;
        }

        /// <summary>
        /// Balance a linguistic molecule using golden ratio
        /// </summary>
        public GoldenRatioBalancingResult BalanceMolecule(LinguisticMolecule molecule)
        {
            if (molecule == null || molecule.Atoms.Count < 2)
                return new GoldenRatioBalancingResult { Success = false, ErrorMessage = "Invalid molecule or insufficient atoms" };

            try
            {
                GoldenRatioBalancingResult result = new GoldenRatioBalancingResult
                {
                    OriginalMolecule = molecule,
                    BalancedMolecule = molecule.Clone(),
                    OriginalRatio = GoldenRatioModels.CalculateGoldenBalance(molecule),
                    Success = true
                };

                if (!_enableOptimization)
                {
                    result.FinalRatio = result.OriginalRatio;
                    result.OptimizationSteps = 0;
                    return result;
                }

                // Perform optimization
                int iterations = 0;
                double currentRatio = result.OriginalRatio;
                double difference = Math.Abs(currentRatio - _targetRatio);
                double previousDifference = difference;
                int stagnationCount = 0;

                while (difference > _tolerance && iterations < _maxIterations)
                {
                    // Apply optimization step
                    bool improved = ApplyOptimizationStep(result.BalancedMolecule, currentRatio);

                    if (!improved)
                    {
                        stagnationCount++;
                        if (stagnationCount >= 3) break; // Prevent infinite loops
                    }
                    else
                    {
                        stagnationCount = 0;
                    }

                    // Recalculate ratio
                    currentRatio = GoldenRatioModels.CalculateGoldenBalance(result.BalancedMolecule);
                    difference = Math.Abs(currentRatio - _targetRatio);

                    // Check if we're making progress
                    if (difference >= previousDifference)
                    {
                        stagnationCount++;
                        if (stagnationCount >= 3) break; // Prevent infinite loops
                    }
                    else
                    {
                        previousDifference = difference;
                        stagnationCount = 0;
                    }

                    iterations++;
                }

                result.FinalRatio = currentRatio;
                result.OptimizationSteps = iterations;
                result.Improvement = Math.Abs(result.OriginalRatio - _targetRatio) - difference;
                result.IsOptimal = difference <= _tolerance;

                // Calculate harmony metrics
                result.HarmonyIndex = GoldenRatioModels.CalculateExpressiveHarmonyIndex(result.BalancedMolecule);
                result.StabilityImprovement = CalculateStabilityImprovement(molecule, result.BalancedMolecule);

                return result;
            }
            catch (Exception ex)
            {
                return new GoldenRatioBalancingResult
                {
                    Success = false,
                    ErrorMessage = $"Error during balancing: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Apply a single optimization step
        /// </summary>
        private bool ApplyOptimizationStep(LinguisticMolecule molecule, double currentRatio)
        {
            if (currentRatio < _targetRatio)
            {
                // Need to increase ratio - add atoms or strengthen bonds
                return IncreaseRatio(molecule);
            }
            else
            {
                // Need to decrease ratio - remove atoms or weaken bonds
                return DecreaseRatio(molecule);
            }
        }

        /// <summary>
        /// Increase golden ratio by adding atoms or strengthening bonds
        /// </summary>
        private bool IncreaseRatio(LinguisticMolecule molecule)
        {
            // Strategy 1: Strengthen existing bonds
            bool strengthened = StrengthenWeakBonds(molecule);
            if (strengthened) return true;

            // Strategy 2: Add connector atoms
            bool added = AddConnectorAtoms(molecule);
            if (added) return true;

            // Strategy 3: Optimize atom positions
            bool optimized = OptimizeAtomPositions(molecule);
            return optimized;
        }

        /// <summary>
        /// Decrease golden ratio by removing atoms or weakening bonds
        /// </summary>
        private bool DecreaseRatio(LinguisticMolecule molecule)
        {
            // Strategy 1: Remove redundant atoms
            bool removed = RemoveRedundantAtoms(molecule);
            if (removed) return true;

            // Strategy 2: Weaken strong bonds
            bool weakened = WeakenStrongBonds(molecule);
            if (weakened) return true;

            // Strategy 3: Merge similar atoms
            bool merged = MergeSimilarAtoms(molecule);
            return merged;
        }

        /// <summary>
        /// Strengthen weak bonds in the molecule
        /// </summary>
        private bool StrengthenWeakBonds(LinguisticMolecule molecule)
        {
            var weakBonds = molecule.Bonds
                .Where(b => b.Type == BondType.Weak && b.Strength < 0.5)
                .ToList();

            if (!weakBonds.Any()) return false;

            foreach (var bond in weakBonds.Take(3)) // Limit to avoid over-optimization
            {
                // Strengthen the bond
                bond.Strength *= 1.2;
                bond.Type = BondType.Medium;

                // Recalculate binding energy
                if (bond.FromAtomIndex < molecule.Atoms.Count && bond.ToAtomIndex < molecule.Atoms.Count)
                {
                    var atom1 = molecule.Atoms[bond.FromAtomIndex];
                    var atom2 = molecule.Atoms[bond.ToAtomIndex];
                    bond.BindingEnergy = bond.CalculateBindingEnergy(atom1, atom2);
                }
            }

            molecule.CalculateMolecularProperties();
            return true;
        }

        /// <summary>
        /// Add connector atoms to improve structure
        /// </summary>
        private bool AddConnectorAtoms(LinguisticMolecule molecule)
        {
            if (molecule.Atoms.Count >= 20) return false; // Don't make molecules too large

            // Find gaps in the structure
            var gaps = FindStructuralGaps(molecule);
            if (!gaps.Any()) return false;

            // Add connector atoms at gaps
            foreach (var gap in gaps.Take(2)) // Limit additions
            {
                var connectorAtom = CreateConnectorAtom(molecule, gap);
                if (connectorAtom != null)
                {
                    molecule.AddAtom(connectorAtom);

                    // Create bonds to nearby atoms
                    CreateBondsToNearbyAtoms(molecule, connectorAtom);
                }
            }

            molecule.CalculateMolecularProperties();
            return true;
        }

        /// <summary>
        /// Optimize atom positions for better golden ratio
        /// </summary>
        private bool OptimizeAtomPositions(LinguisticMolecule molecule)
        {
            bool modified = false;

            // Reorder atoms to improve golden ratio distribution
            var reorderedAtoms = ReorderAtomsForGoldenRatio(molecule.Atoms);

            if (reorderedAtoms.Count != molecule.Atoms.Count)
            {
                molecule.Atoms = reorderedAtoms;

                // Update bonds
                UpdateBondsAfterReordering(molecule);

                molecule.CalculateMolecularProperties();
                modified = true;
            }

            return modified;
        }

        /// <summary>
        /// Remove redundant atoms from the molecule
        /// </summary>
        private bool RemoveRedundantAtoms(LinguisticMolecule molecule)
        {
            if (molecule.Atoms.Count <= 3) return false; // Keep minimum size

            var redundantAtoms = FindRedundantAtoms(molecule);
            if (!redundantAtoms.Any()) return false;

            // Remove redundant atoms
            foreach (var atomIndex in redundantAtoms.Take(2).OrderByDescending(i => i)) // Remove from end
            {
                if (atomIndex < molecule.Atoms.Count)
                {
                    molecule.Atoms.RemoveAt(atomIndex);

                    // Remove related bonds
                    molecule.Bonds.RemoveAll(b => b.FromAtomIndex == atomIndex || b.ToAtomIndex == atomIndex);

                    // Update bond indices
                    UpdateBondIndices(molecule, atomIndex);
                }
            }

            molecule.CalculateMolecularProperties();
            return true;
        }

        /// <summary>
        /// Weaken overly strong bonds
        /// </summary>
        private bool WeakenStrongBonds(LinguisticMolecule molecule)
        {
            var strongBonds = molecule.Bonds
                .Where(b => b.Type == BondType.Strong && b.Strength > 2.0)
                .ToList();

            if (!strongBonds.Any()) return false;

            foreach (var bond in strongBonds.Take(2))
            {
                // Weaken the bond
                bond.Strength *= 0.8;
                bond.Type = BondType.Medium;

                // Recalculate binding energy
                if (bond.FromAtomIndex < molecule.Atoms.Count && bond.ToAtomIndex < molecule.Atoms.Count)
                {
                    var atom1 = molecule.Atoms[bond.FromAtomIndex];
                    var atom2 = molecule.Atoms[bond.ToAtomIndex];
                    bond.BindingEnergy = bond.CalculateBindingEnergy(atom1, atom2);
                }
            }

            molecule.CalculateMolecularProperties();
            return true;
        }

        /// <summary>
        /// Merge similar atoms
        /// </summary>
        private bool MergeSimilarAtoms(LinguisticMolecule molecule)
        {
            if (molecule.Atoms.Count <= 3) return false;

            var similarPairs = FindSimilarAtomPairs(molecule);
            if (!similarPairs.Any()) return false;

            // Merge the most similar pair
            var pair = similarPairs.First();
            int index1 = pair.Item1;
            int index2 = pair.Item2;

            if (index1 < molecule.Atoms.Count && index2 < molecule.Atoms.Count)
            {
                var atom1 = molecule.Atoms[index1];
                var atom2 = molecule.Atoms[index2];

                // Create merged atom
                var mergedAtom = CreateMergedAtom(atom1, atom2);

                // Remove original atoms (remove higher index first)
                int higherIndex = Math.Max(index1, index2);
                int lowerIndex = Math.Min(index1, index2);

                molecule.Atoms.RemoveAt(higherIndex);
                molecule.Atoms.RemoveAt(lowerIndex);

                // Add merged atom
                molecule.Atoms.Insert(lowerIndex, mergedAtom);

                // Update bonds
                UpdateBondsAfterMerge(molecule, index1, index2, lowerIndex);

                molecule.CalculateMolecularProperties();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Find structural gaps in the molecule
        /// </summary>
        private List<int> FindStructuralGaps(LinguisticMolecule molecule)
        {
            List<int> gaps = new List<int>();

            for (int i = 1; i < molecule.Atoms.Count - 1; i++)
            {
                // Check if current atom is poorly connected
                bool weaklyConnected = true;

                foreach (var bond in molecule.Bonds)
                {
                    if ((bond.FromAtomIndex == i || bond.ToAtomIndex == i) && bond.Strength > 0.3)
                    {
                        weaklyConnected = false;
                        break;
                    }
                }

                if (weaklyConnected)
                {
                    gaps.Add(i);
                }
            }

            return gaps;
        }

        /// <summary>
        /// Create a connector atom
        /// </summary>
        private LinguisticAtom CreateConnectorAtom(LinguisticMolecule molecule, int position)
        {
            if (position <= 0 || position >= molecule.Atoms.Count - 1)
                return null;

            var prevAtom = molecule.Atoms[position - 1];
            var nextAtom = molecule.Atoms[position + 1];

            // Create a connector that bridges the gap
            return new LinguisticAtom
            {
                Text = "connector",
                Type = AtomType.Symbol,
                Language = molecule.Language,
                Charge = (prevAtom.Charge + nextAtom.Charge) / 2.0,
                Mass = (prevAtom.Mass + nextAtom.Mass) / 2.0,
                Energy = (prevAtom.Energy + nextAtom.Energy) / 2.0,
                Spin = (prevAtom.Spin + nextAtom.Spin) / 2.0,
                Entropy = (prevAtom.Entropy + nextAtom.Entropy) / 2.0,
                Position = position
            };
        }

        /// <summary>
        /// Create bonds to nearby atoms
        /// </summary>
        private void CreateBondsToNearbyAtoms(LinguisticMolecule molecule, LinguisticAtom connectorAtom)
        {
            int connectorIndex = molecule.Atoms.IndexOf(connectorAtom);

            for (int i = 0; i < molecule.Atoms.Count; i++)
            {
                if (i == connectorIndex) continue;

                var atom = molecule.Atoms[i];
                double distance = Math.Abs(i - connectorIndex);

                if (distance <= 2) // Only connect to nearby atoms
                {
                    var bond = new LinguisticBond
                    {
                        FromAtomIndex = Math.Min(connectorIndex, i),
                        ToAtomIndex = Math.Max(connectorIndex, i),
                        Distance = distance,
                        Type = distance <= 1 ? BondType.Medium : BondType.Weak,
                        Strength = 0.5,
                        Entanglement = QuantumModels.CalculateEntanglement(connectorAtom, atom)
                    };

                    bond.BindingEnergy = bond.CalculateBindingEnergy(connectorAtom, atom);
                    molecule.Bonds.Add(bond);
                }
            }
        }

        /// <summary>
        /// Reorder atoms for golden ratio optimization
        /// </summary>
        private List<LinguisticAtom> ReorderAtomsForGoldenRatio(List<LinguisticAtom> atoms)
        {
            // Sort atoms by mass (heavier atoms toward the center)
            var sorted = atoms.OrderByDescending(a => a.Mass).ToList();

            // Create golden ratio distribution
            int coreSize = (int)Math.Ceiling(atoms.Count / _targetRatio);
            int expansionSize = atoms.Count - coreSize;

            List<LinguisticAtom> reordered = new List<LinguisticAtom>();

            // Add core atoms (heaviest)
            reordered.AddRange(sorted.Take(coreSize));

            // Add expansion atoms (lightest)
            reordered.AddRange(sorted.Skip(coreSize));

            return reordered;
        }

        /// <summary>
        /// Update bonds after reordering
        /// </summary>
        private void UpdateBondsAfterReordering(LinguisticMolecule molecule)
        {
            // Clear existing bonds and recreate them
            molecule.Bonds.Clear();

            for (int i = 0; i < molecule.Atoms.Count; i++)
            {
                for (int j = i + 1; j < molecule.Atoms.Count; j++)
                {
                    var atom1 = molecule.Atoms[i];
                    var atom2 = molecule.Atoms[j];

                    double distance = j - i;
                    double entanglement = QuantumModels.CalculateEntanglement(atom1, atom2);
                    BondType bondType = distance <= 2 ? BondType.Medium : BondType.Weak;

                    var bond = new LinguisticBond
                    {
                        FromAtomIndex = i,
                        ToAtomIndex = j,
                        Distance = distance,
                        Entanglement = entanglement,
                        Type = bondType,
                        Strength = 0.5
                    };

                    bond.BindingEnergy = bond.CalculateBindingEnergy(atom1, atom2);
                    molecule.Bonds.Add(bond);
                }
            }
        }

        /// <summary>
        /// Find redundant atoms
        /// </summary>
        private List<int> FindRedundantAtoms(LinguisticMolecule molecule)
        {
            List<int> redundant = new List<int>();

            for (int i = 0; i < molecule.Atoms.Count; i++)
            {
                var atom = molecule.Atoms[i];

                // Check if atom has very weak connections
                var connectedBonds = molecule.Bonds.Where(b => b.FromAtomIndex == i || b.ToAtomIndex == i).ToList();

                if (connectedBonds.All(b => b.Strength < 0.1))
                {
                    redundant.Add(i);
                }
            }

            return redundant;
        }

        /// <summary>
        /// Find similar atom pairs
        /// </summary>
        private List<Tuple<int, int>> FindSimilarAtomPairs(LinguisticMolecule molecule)
        {
            List<Tuple<int, int>> similarPairs = new List<Tuple<int, int>>();

            for (int i = 0; i < molecule.Atoms.Count; i++)
            {
                for (int j = i + 1; j < molecule.Atoms.Count; j++)
                {
                    var atom1 = molecule.Atoms[i];
                    var atom2 = molecule.Atoms[j];

                    double similarity = atom1.CalculateSimilarity(atom2);

                    if (similarity > 0.8) // Very similar
                    {
                        similarPairs.Add(new Tuple<int, int>(i, j));
                    }
                }
            }

            return similarPairs.OrderByDescending(p =>
                molecule.Atoms[p.Item1].CalculateSimilarity(molecule.Atoms[p.Item2])).ToList();
        }

        /// <summary>
        /// Create merged atom from two similar atoms
        /// </summary>
        private LinguisticAtom CreateMergedAtom(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            return new LinguisticAtom
            {
                Text = atom1.Text + "+" + atom2.Text,
                Type = atom1.Type, // Keep the type of the first atom
                Language = atom1.Language,
                Charge = (atom1.Charge + atom2.Charge) / 2.0,
                Mass = (atom1.Mass + atom2.Mass) / 2.0,
                Energy = (atom1.Energy + atom2.Energy) / 2.0,
                Spin = (atom1.Spin + atom2.Spin) / 2.0,
                Entropy = (atom1.Entropy + atom2.Entropy) / 2.0,
                Frequency = (atom1.Frequency + atom2.Frequency) / 2.0
            };
        }

        /// <summary>
        /// Update bond indices after atom removal
        /// </summary>
        private void UpdateBondIndices(LinguisticMolecule molecule, int removedIndex)
        {
            foreach (var bond in molecule.Bonds)
            {
                if (bond.FromAtomIndex > removedIndex)
                    bond.FromAtomIndex--;
                if (bond.ToAtomIndex > removedIndex)
                    bond.ToAtomIndex--;
            }
        }

        /// <summary>
        /// Update bonds after atom merge
        /// </summary>
        private void UpdateBondsAfterMerge(LinguisticMolecule molecule, int index1, int index2, int newIndex)
        {
            // Remove bonds connected to merged atoms
            molecule.Bonds.RemoveAll(b => b.FromAtomIndex == index1 || b.ToAtomIndex == index1 ||
                                        b.FromAtomIndex == index2 || b.ToAtomIndex == index2);

            // Update indices
            UpdateBondIndices(molecule, Math.Max(index1, index2));
            UpdateBondIndices(molecule, Math.Min(index1, index2));

            // Recreate bonds for the new atom
            var newAtom = molecule.Atoms[newIndex];
            for (int i = 0; i < molecule.Atoms.Count; i++)
            {
                if (i == newIndex) continue;

                var atom = molecule.Atoms[i];
                double distance = Math.Abs(i - newIndex);

                var bond = new LinguisticBond
                {
                    FromAtomIndex = Math.Min(newIndex, i),
                    ToAtomIndex = Math.Max(newIndex, i),
                    Distance = distance,
                    Type = distance <= 2 ? BondType.Medium : BondType.Weak,
                    Strength = 0.5,
                    Entanglement = QuantumModels.CalculateEntanglement(newAtom, atom)
                };

                bond.BindingEnergy = bond.CalculateBindingEnergy(newAtom, atom);
                molecule.Bonds.Add(bond);
            }
        }

        /// <summary>
        /// Calculate stability improvement
        /// </summary>
        private double CalculateStabilityImprovement(LinguisticMolecule original, LinguisticMolecule balanced)
        {
            return balanced.Stability - original.Stability;
        }

        /// <summary>
        /// Balance multiple molecules
        /// </summary>
        public List<GoldenRatioBalancingResult> BalanceMolecules(List<LinguisticMolecule> molecules)
        {
            List<GoldenRatioBalancingResult> results = new List<GoldenRatioBalancingResult>();

            foreach (var molecule in molecules)
            {
                var result = BalanceMolecule(molecule);
                results.Add(result);
            }

            return results;
        }

        /// <summary>
        /// Get golden ratio analysis for a molecule
        /// </summary>
        public GoldenRatioAnalysis AnalyzeGoldenRatio(LinguisticMolecule molecule)
        {
            double currentRatio = GoldenRatioModels.CalculateGoldenBalance(molecule);
            double harmonyIndex = GoldenRatioModels.CalculateExpressiveHarmonyIndex(molecule);
            bool followsFibonacci = GoldenRatioModels.FollowsFibonacciPattern(molecule);

            return new GoldenRatioAnalysis
            {
                CurrentRatio = currentRatio,
                TargetRatio = _targetRatio,
                HarmonyIndex = harmonyIndex,
                FollowsFibonacciPattern = followsFibonacci,
                DeviationFromTarget = Math.Abs(currentRatio - _targetRatio),
                IsBalanced = Math.Abs(currentRatio - _targetRatio) <= _tolerance,
                Stability = molecule.Stability,
                GoldenAngle = GoldenRatioModels.CalculateGoldenAngle(),
                FibonacciSequence = GoldenRatioModels.CalculateFibonacciSequence(10)
            };
        }
    }

    /// <summary>
    /// Result of golden ratio balancing
    /// </summary>
    public class GoldenRatioBalancingResult
    {
        public LinguisticMolecule OriginalMolecule { get; set; }
        public LinguisticMolecule BalancedMolecule { get; set; }
        public double OriginalRatio { get; set; }
        public double FinalRatio { get; set; }
        public double Improvement { get; set; }
        public int OptimizationSteps { get; set; }
        public bool Success { get; set; }
        public bool IsOptimal { get; set; }
        public double HarmonyIndex { get; set; }
        public double StabilityImprovement { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Golden ratio analysis
    /// </summary>
    public class GoldenRatioAnalysis
    {
        public double CurrentRatio { get; set; }
        public double TargetRatio { get; set; }
        public double HarmonyIndex { get; set; }
        public bool FollowsFibonacciPattern { get; set; }
        public double DeviationFromTarget { get; set; }
        public bool IsBalanced { get; set; }
        public double Stability { get; set; }
        public double GoldenAngle { get; set; }
        public List<int> FibonacciSequence { get; set; }
    }
}