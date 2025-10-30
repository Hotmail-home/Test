using System;
using System.Collections.Generic;
using System.Linq;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Represents a linguistic atom with physical properties
    /// </summary>
    [Serializable]
    public class LinguisticAtom
    {
        public string Text { get; set; } = string.Empty;
        public string Word { get => Text; set => Text = value; } // Convenience property
        public AtomType Type { get; set; }
        public Language Language { get; set; }
        public CodeType CodeType { get; set; }

        // Physical properties
        public double Charge { get; set; }  // Positive for meaningful, negative for meaningless
        public double Mass { get; set; }    // Semantic weight/importance
        public double Energy { get; set; }  // Activation energy
        public double Spin { get; set; }    // Angular momentum (complexity)
        public double Entropy { get; set; } // Uncertainty/randomness
        public double Momentum { get; set; } // Linear momentum
        public double Uncertainty { get; set; } // Quantum uncertainty

        // Quantum properties
        public bool IsCollapsed { get; set; } = true;
        public Dictionary<string, double> SenseProbabilities { get; set; } = new Dictionary<string, double>();

        // Position in molecule
        public int Position { get; set; }
        public int SentenceIndex { get; set; }
        public int ParagraphIndex { get; set; }

        // Context information
        public List<string> Context { get; set; } = new List<string>();
        public string Stem { get; set; } = string.Empty;
        public string Root { get; set; } = string.Empty;
        public List<string> Morphemes { get; set; } = new List<string>();

        // Statistical properties
        public double Frequency { get; set; }
        public double TfIdf { get; set; }
        public double SemanticSimilarity { get; set; }
        
        // Wave properties
        public double Wavelength { get; set; } = 1.0;
        public double Stability { get; set; } = 1.0;

        public LinguisticAtom()
        {
            InitializePhysicalProperties();
        }

        public LinguisticAtom(string text, AtomType type, Language language)
        {
            Text = text;
            Type = type;
            Language = language;
            InitializePhysicalProperties();
            CalculatePhysicalProperties();
        }

        /// <summary>
        /// Initialize basic physical properties
        /// </summary>
        private void InitializePhysicalProperties()
        {
            Charge = 0.0;
            Mass = 1.0;
            Energy = 1.0;
            Spin = 0.5;
            Entropy = 0.1;
            Momentum = 1.0;
            Uncertainty = 0.1;
        }

        /// <summary>
        /// Calculate physical properties based on text characteristics
        /// </summary>
        public void CalculatePhysicalProperties()
        {
            if (string.IsNullOrEmpty(Text)) return;

            // Calculate mass based on length and complexity
            Mass = CalculateMass();

            // Calculate charge based on semantic meaning
            Charge = CalculateCharge();

            // Calculate energy based on position and context
            Energy = CalculateEnergy();

            // Calculate spin based on morphological complexity
            Spin = CalculateSpin();

            // Calculate entropy based on uncertainty
            Entropy = CalculateEntropy();

            // Calculate momentum based on mass and velocity
            Momentum = CalculateMomentum();

            // Calculate quantum uncertainty
            Uncertainty = CalculateUncertainty();
        }

        /// <summary>
        /// Calculate atomic mass based on text characteristics
        /// </summary>
        private double CalculateMass()
        {
            double baseMass = Text.Length;

            // Add mass for complex characters
            baseMass += Text.Count(c => char.IsLetter(c) && c > 127) * 0.5;

            // Add mass for numbers
            baseMass += Text.Count(char.IsDigit) * 0.3;

            // Add mass for symbols
            baseMass += Text.Count(c => !char.IsLetterOrDigit(c)) * 0.2;

            // Adjust for word type
            switch (Type)
            {
                case AtomType.Mathematical:
                    baseMass *= 1.5;
                    break;
                case AtomType.Code:
                    baseMass *= 1.3;
                    break;
                case AtomType.Quranic:
                    baseMass *= 2.0;
                    break;
                case AtomType.Emoji:
                    baseMass *= 0.8;
                    break;
            }

            return Math.Max(0.1, baseMass);
        }

        /// <summary>
        /// Calculate atomic charge based on semantic meaning
        /// </summary>
        private double CalculateCharge()
        {
            double charge = 0.0;

            // Positive charge for meaningful content
            if (Type == AtomType.Word || Type == AtomType.Quranic)
                charge += 1.0;

            // Negative charge for separators
            if (Type == AtomType.Symbol && ",.;:!?".Contains(Text))
                charge -= 0.5;

            // Adjust for language
            if (Language == Language.Arabic)
                charge += 0.2;
            else if (Language == Language.English)
                charge += 0.1;

            return Math.Max(-2.0, Math.Min(2.0, charge));
        }

        /// <summary>
        /// Calculate atomic energy based on position and context
        /// </summary>
        private double CalculateEnergy()
        {
            double energy = 1.0;

            // Position-based energy
            energy += Position * 0.1;

            // Context-based energy
            energy += Context.Count * 0.05;

            // Frequency-based energy (inverse relationship)
            if (Frequency > 0)
                energy += 1.0 / (1.0 + Frequency);

            return Math.Max(0.1, energy);
        }

        /// <summary>
        /// Calculate atomic spin based on morphological complexity
        /// </summary>
        private double CalculateSpin()
        {
            double spin = 0.5;

            // Add spin for morphemes
            spin += Morphemes.Count * 0.1;

            // Add spin for multiple senses
            spin += SenseProbabilities.Count * 0.2;

            // Adjust for complexity
            if (!string.IsNullOrEmpty(Stem) && Stem != Text)
                spin += 0.3;

            if (!string.IsNullOrEmpty(Root) && Root != Text)
                spin += 0.2;

            return Math.Max(0.0, Math.Min(1.0, spin));
        }

        /// <summary>
        /// Calculate atomic entropy based on uncertainty
        /// </summary>
        private double CalculateEntropy()
        {
            double entropy = 0.1;

            // Calculate Shannon entropy for sense probabilities
            if (SenseProbabilities.Count > 0)
            {
                foreach (var prob in SenseProbabilities.Values)
                {
                    if (prob > 0)
                        entropy -= prob * Math.Log(prob);
                }
            }

            // Add entropy for mixed language
            if (Language == Language.Mixed)
                entropy += 0.3;

            // Add entropy for unknown types
            if (Type == AtomType.Mixed)
                entropy += 0.2;

            return Math.Max(0.0, Math.Min(1.0, entropy));
        }

        /// <summary>
        /// Calculate atomic momentum based on mass and velocity
        /// </summary>
        private double CalculateMomentum()
        {
            // Velocity based on position change and context
            double velocity = 1.0 + Position * 0.1 + Context.Count * 0.05;
            
            // Momentum = mass × velocity
            double momentum = Mass * velocity;
            
            // Adjust for atom type
            switch (Type)
            {
                case AtomType.Mathematical:
                    momentum *= 1.2;
                    break;
                case AtomType.Code:
                    momentum *= 1.1;
                    break;
                case AtomType.Quranic:
                    momentum *= 0.8;
                    break;
            }
            
            return Math.Max(0.1, momentum);
        }

        /// <summary>
        /// Calculate quantum uncertainty based on Heisenberg principle
        /// </summary>
        private double CalculateUncertainty()
        {
            // Base uncertainty from entropy
            double uncertainty = Entropy;
            
            // Add uncertainty from multiple senses
            uncertainty += SenseProbabilities.Count * 0.1;
            
            // Add uncertainty from mixed language
            if (Language == Language.Mixed)
                uncertainty += 0.2;
            
            // Add uncertainty from position (Δx × Δp ≥ ℏ/2)
            double positionUncertainty = 0.1;
            double momentumUncertainty = Momentum * 0.1;
            uncertainty += Math.Max(0.05, positionUncertainty * momentumUncertainty);
            
            return Math.Max(0.0, Math.Min(1.0, uncertainty));
        }

        /// <summary>
        /// Calculate semantic similarity with another atom
        /// </summary>
        public double CalculateSimilarity(LinguisticAtom other)
        {
            if (other == null) return 0.0;

            double similarity = 0.0;

            // Text similarity
            if (Text == other.Text)
                similarity += 1.0;
            else if (Text.Contains(other.Text) || other.Text.Contains(Text))
                similarity += 0.5;

            // Type similarity
            if (Type == other.Type)
                similarity += 0.3;

            // Language similarity
            if (Language == other.Language)
                similarity += 0.2;

            // Physical property similarity
            similarity += (1.0 - Math.Abs(Charge - other.Charge) / 2.0) * 0.1;
            similarity += (1.0 - Math.Abs(Mass - other.Mass) / Math.Max(Mass, other.Mass)) * 0.1;

            return Math.Min(1.0, similarity);
        }

        /// <summary>
        /// Create a copy of this atom
        /// </summary>
        public LinguisticAtom Clone()
        {
            return new LinguisticAtom
            {
                Text = Text,
                Type = Type,
                Language = Language,
                CodeType = CodeType,
                Charge = Charge,
                Mass = Mass,
                Energy = Energy,
                Spin = Spin,
                Entropy = Entropy,
                Momentum = Momentum,
                Uncertainty = Uncertainty,
                IsCollapsed = IsCollapsed,
                SenseProbabilities = new Dictionary<string, double>(SenseProbabilities),
                Position = Position,
                SentenceIndex = SentenceIndex,
                ParagraphIndex = ParagraphIndex,
                Context = new List<string>(Context),
                Stem = Stem,
                Root = Root,
                Morphemes = new List<string>(Morphemes),
                Frequency = Frequency,
                TfIdf = TfIdf,
                SemanticSimilarity = SemanticSimilarity
            };
        }

        public override string ToString()
        {
            return $"{Text} (M:{Mass:F2}, C:{Charge:F2}, E:{Energy:F2})";
        }
    }

    /// <summary>
    /// Represents a bond between linguistic atoms
    /// </summary>
    [Serializable]
    public class LinguisticBond
    {
        public int FromAtomIndex { get; set; }
        public int ToAtomIndex { get; set; }
        public BondType Type { get; set; }
        public double Distance { get; set; }
        public double Strength { get; set; }
        public double Entanglement { get; set; }
        public double BindingEnergy { get; set; }
        
        // Convenience properties for direct atom access
        public LinguisticAtom Atom1 { get; set; }
        public LinguisticAtom Atom2 { get; set; }

        /// <summary>
        /// Calculate binding energy between two atoms
        /// </summary>
        public double CalculateBindingEnergy(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            if (atom1 == null || atom2 == null) return 0.0;

            double energy = 0.0;

            // Base energy from bond type
            switch (Type)
            {
                case BondType.Strong:
                    energy = 10.0;
                    break;
                case BondType.Medium:
                    energy = 5.0;
                    break;
                case BondType.Weak:
                    energy = 1.0;
                    break;
                case BondType.Quantum:
                    energy = 15.0;
                    break;
            }

            // Distance factor (inverse relationship)
            energy *= Math.Exp(-Distance / 5.0);

            // Similarity factor
            double similarity = atom1.CalculateSimilarity(atom2);
            energy *= (1.0 + similarity);

            // Entanglement factor
            energy *= (1.0 + Entanglement);

            return energy;
        }

        public override string ToString()
        {
            return $"Bond {FromAtomIndex}-{ToAtomIndex} ({Type}, E:{BindingEnergy:F2})";
        }
    }

    /// <summary>
    /// Represents a linguistic molecule (collection of atoms)
    /// </summary>
    [Serializable]
    public class LinguisticMolecule
    {
        public List<LinguisticAtom> Atoms { get; set; } = new List<LinguisticAtom>();
        public List<LinguisticBond> Bonds { get; set; } = new List<LinguisticBond>();
        public MoleculeType Type { get; set; }
        public Language Language { get; set; }
        public string OriginalText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public double Confidence { get; set; } = 1.0;

        // Physical properties
        public double TotalMass { get; set; }
        public double TotalEnergy { get; set; }
        public double Energy { get; set; }
        public double TotalCharge { get; set; }
        public double Stability { get; set; }
        public double GoldenRatio { get; set; }
        public double OverallComplexity { get; set; }
        public QuantumProperties QuantumProperties { get; set; }

        public LinguisticMolecule()
        {
            QuantumProperties = new QuantumProperties();
            CalculateMolecularProperties();
        }

        public LinguisticMolecule(string text, MoleculeType type, Language language)
        {
            OriginalText = text;
            Type = type;
            Language = language;
            QuantumProperties = new QuantumProperties();
            CalculateMolecularProperties();
        }

        /// <summary>
        /// Calculate molecular physical properties
        /// </summary>
        public void CalculateMolecularProperties()
        {
            // Calculate total mass
            TotalMass = Atoms.Sum(a => a.Mass);

            // Calculate total energy
            TotalEnergy = Atoms.Sum(a => a.Energy);

            // Calculate total charge
            TotalCharge = Atoms.Sum(a => a.Charge);

            // Calculate stability
            Stability = CalculateStability();

            // Calculate golden ratio
            GoldenRatio = CalculateGoldenRatio();

            // Calculate overall complexity
            OverallComplexity = CalculateOverallComplexity();
        }

        /// <summary>
        /// Calculate molecular stability
        /// </summary>
        public double CalculateStability()
        {
            if (Atoms.Count == 0) return 0.0;

            double stability = 1.0;

            // Energy-based stability
            double avgEnergy = TotalEnergy / Atoms.Count;
            stability *= Math.Exp(-Math.Abs(avgEnergy - 1.0));

            // Charge-based stability
            double chargeBalance = Math.Abs(TotalCharge);
            stability *= Math.Exp(-chargeBalance / 10.0);

            // Bond-based stability
            if (Bonds.Count > 0)
            {
                double avgBondStrength = Bonds.Average(b => b.Strength);
                stability *= avgBondStrength;
            }

            return Math.Max(0.0, Math.Min(1.0, stability));
        }

        /// <summary>
        /// Calculate golden ratio for the molecule
        /// </summary>
        public double CalculateGoldenRatio()
        {
            if (Atoms.Count < 2) return 0.0;

            // Divide molecule into core and expansion
            int coreSize = (int)Math.Ceiling(Atoms.Count / 2.618); // 1/φ²
            int expansionSize = Atoms.Count - coreSize;

            return expansionSize > 0 ? (double)Atoms.Count / coreSize : 0.0;
        }

        /// <summary>
        /// Calculate overall complexity for the molecule
        /// </summary>
        public double CalculateOverallComplexity()
        {
            if (Atoms.Count == 0) return 0.0;

            double complexity = 1.0;

            // Base complexity from atom count
            complexity += Atoms.Count * 0.1;

            // Complexity from atom types
            var uniqueTypes = Atoms.Select(a => a.Type).Distinct().Count();
            complexity += uniqueTypes * 0.5;

            // Complexity from bonds
            complexity += Bonds.Count * 0.3;

            // Complexity from language diversity
            var uniqueLanguages = Atoms.Select(a => a.Language).Distinct().Count();
            complexity += uniqueLanguages * 0.4;

            // Complexity from quantum properties
            complexity += QuantumProperties.Coherence * 0.2;
            complexity += QuantumProperties.Entanglement * 0.3;

            // Complexity from physical properties
            complexity += Math.Abs(TotalCharge) * 0.1;
            complexity += TotalEnergy * 0.05;
            complexity += Stability * 0.15;

            return Math.Max(0.0, Math.Min(10.0, complexity));
        }

        /// <summary>
        /// Calculate total binding energy
        /// </summary>
        public double CalculateTotalBindingEnergy()
        {
            double total = 0.0;
            foreach (var bond in Bonds)
            {
                if (bond.FromAtomIndex >= 0 && bond.FromAtomIndex < Atoms.Count &&
                    bond.ToAtomIndex >= 0 && bond.ToAtomIndex < Atoms.Count)
                {
                    total += bond.CalculateBindingEnergy(Atoms[bond.FromAtomIndex], Atoms[bond.ToAtomIndex]);
                }
            }
            return total;
        }

        /// <summary>
        /// Add an atom to the molecule
        /// </summary>
        public void AddAtom(LinguisticAtom atom)
        {
            if (atom != null)
            {
                atom.Position = Atoms.Count;
                Atoms.Add(atom);
                CalculateMolecularProperties();
            }
        }

        /// <summary>
        /// Add a bond to the molecule
        /// </summary>
        public void AddBond(LinguisticBond bond)
        {
            if (bond != null && bond.FromAtomIndex >= 0 && bond.FromAtomIndex < Atoms.Count &&
                bond.ToAtomIndex >= 0 && bond.ToAtomIndex < Atoms.Count)
            {
                Bonds.Add(bond);
                CalculateMolecularProperties();
            }
        }

        /// <summary>
        /// Get text representation of the molecule
        /// </summary>
        public string GetText()
        {
            return string.Join(" ", Atoms.Select(a => a.Text));
        }

        /// <summary>
        /// Create a deep clone of this molecule
        /// </summary>
        public LinguisticMolecule Clone()
        {
            var clone = new LinguisticMolecule
            {
                Type = this.Type,
                Language = this.Language,
                OriginalText = this.OriginalText,
                CreatedAt = this.CreatedAt,
                Confidence = this.Confidence,
                TotalMass = this.TotalMass,
                TotalEnergy = this.TotalEnergy,
                TotalCharge = this.TotalCharge,
                Stability = this.Stability,
                GoldenRatio = this.GoldenRatio
            };

            // Clone atoms
            foreach (var atom in this.Atoms)
            {
                clone.Atoms.Add(atom.Clone());
            }

            // Clone bonds
            foreach (var bond in this.Bonds)
            {
                clone.Bonds.Add(new LinguisticBond
                {
                    FromAtomIndex = bond.FromAtomIndex,
                    ToAtomIndex = bond.ToAtomIndex,
                    Type = bond.Type,
                    Strength = bond.Strength,
                    Distance = bond.Distance
                });
            }

            return clone;
        }

        public override string ToString()
        {
            return $"Molecule ({Atoms.Count} atoms, {Bonds.Count} bonds, S:{Stability:F2})";
        }
    }

    /// <summary>
    /// Types of linguistic atoms
    /// </summary>
    public enum AtomType
    {
        Word,           // Regular word
        Number,         // Number
        Symbol,         // Symbol
        Emoji,          // Emoji
        Mathematical,   // Mathematical equation
        Code,           // Programming code
        Quranic,        // Quranic text
        Mixed           // Mixed content
    }

    /// <summary>
    /// Types of linguistic bonds
    /// </summary>
    public enum BondType
    {
        Strong,         // Strong bond (nuclear)
        Medium,         // Medium bond (electromagnetic)
        Weak,           // Weak bond (gravitational)
        Quantum         // Quantum bond (entanglement)
    }

    /// <summary>
    /// Types of linguistic molecules
    /// </summary>
    public enum MoleculeType
    {
        Text,           // Simple text
        Sentence,       // Sentence
        Paragraph,      // Paragraph
        QuranicVerse,   // Quranic verse
        CodeBlock,      // Code block
        Equation        // Mathematical equation
    }

    /// <summary>
    /// Supported languages
    /// </summary>
    public enum Language
    {
        Unknown,
        Arabic,
        English,
        French,
        German,
        Spanish,
        Chinese,
        Japanese,
        Russian,
        Urdu,
        Persian,
        Hebrew,
        Mixed
    }

    /// <summary>
    /// Types of programming code
    /// </summary>
    public enum CodeType
    {
        CSharp,
        Java,
        Python,
        JavaScript,
        SQL,
        HTML,
        CSS,
        Unknown
    }

    /// <summary>
    /// Types of correlation between linguistic atoms
    /// </summary>
    public enum CorrelationType
    {
        Semantic,
        Syntactic,
        Pragmatic,
        Phonological,
        Morphological,
        Mixed,
        None
    }

    /// <summary>
    /// Quantum properties for linguistic molecules
    /// </summary>
    [Serializable]
    public class QuantumProperties
    {
        public double FieldStrength { get; set; }
        public string State { get; set; } = "Unknown";
        public double Coherence { get; set; }
        public double Entanglement { get; set; }
        public double Superposition { get; set; }
        public double Stability { get; set; }
        public DateTime LastMeasured { get; set; } = DateTime.Now;

        public QuantumProperties()
        {
            FieldStrength = 0.5;
            Coherence = 0.8;
            Entanglement = 0.3;
            Superposition = 0.6;
            Stability = 0.7;
        }
    }
}