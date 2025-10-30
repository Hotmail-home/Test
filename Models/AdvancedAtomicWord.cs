using System;
using System.Collections.Generic;
using System.Linq;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Represents an advanced atomic word with enhanced quantum and semantic properties
    /// </summary>
    [Serializable]
    public class AdvancedAtomicWord : LinguisticAtom
    {
        // Enhanced quantum properties
        public ComplexNumber WaveFunction { get; set; }
        public double CoherenceLength { get; set; }
        public double EntanglementStrength { get; set; }
        public QuantumState QuantumState { get; set; }
        public double Phase { get; set; }
        public double Frequency { get; set; }
        public double Wavelength { get; set; }
        public double Amplitude { get; set; }
        
        // Additional properties needed by AdvancedAtomicLinguisticModel
        public string OriginalWord { get; set; }
        public int EnergyLevel { get; set; }
        public double AngularMomentum { get; set; }
        public double MagneticMoment { get; set; }
        public double Lifetime { get; set; }
        public List<string> DecayChannels { get; set; } = new List<string>();
        public double InteractionProbability { get; set; }
        public double CoherenceTime { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Semantic properties
        public double SemanticCharge { get; set; }
        public double SemanticMass { get; set; }
        public double SemanticEnergy { get; set; }
        public double SemanticSpin { get; set; }
        public double SemanticMomentum { get; set; }
        public List<string> SemanticFields { get; set; } = new List<string>();
        
        // Advanced properties
        public double Stability { get; set; }
        public double Complexity { get; set; }
        public double InformationContent { get; set; }
        public double ProcessingPower { get; set; }
        public List<AdvancedAtomicWord> EntangledPartners { get; set; } = new List<AdvancedAtomicWord>();
        
        // Contextual properties
        public Dictionary<string, double> ContextualWeights { get; set; } = new Dictionary<string, double>();
        public List<string> PossibleMeanings { get; set; } = new List<string>();
        public double AmbiguityLevel { get; set; }
        public double ConfidenceLevel { get; set; }
        
        // Relativistic properties
        public double RelativisticMass { get; set; }
        public double TimeDilation { get; set; }
        public double LengthContraction { get; set; }
        public double SpacetimeCurvature { get; set; }
        
        // Nuclear properties
        public double NuclearBindingEnergy { get; set; }
        public double HalfLife { get; set; }
        public DecayType DecayMode { get; set; }
        public bool IsRadioactive { get; set; }
        
        // Optical properties
        public double RefractiveIndex { get; set; }
        public double AbsorptionCoefficient { get; set; }
        public double ScatteringCrossSection { get; set; }
        public double Polarization { get; set; }
        
        // Thermodynamic properties
        public double Temperature { get; set; }
        public double HeatCapacity { get; set; }
        public double Entropy { get; set; }
        public double Enthalpy { get; set; }
        public double GibbsFreeEnergy { get; set; }

        public AdvancedAtomicWord() : base()
        {
            InitializeAdvancedProperties();
        }

        public AdvancedAtomicWord(string text, AtomType type, Language language) : base(text, type, language)
        {
            InitializeAdvancedProperties();
            CalculateAdvancedProperties();
        }

        /// <summary>
        /// Initialize advanced properties with default values
        /// </summary>
        private void InitializeAdvancedProperties()
        {
            // Quantum properties
            WaveFunction = new ComplexNumber(1.0, 0.0);
            CoherenceLength = 1.0;
            EntanglementStrength = 0.0;
            QuantumState = QuantumState.Ground;
            Phase = 0.0;
            Frequency = 1.0;
            Wavelength = 1.0;
            Amplitude = 1.0;
            
            // Additional properties
            OriginalWord = Text;
            EnergyLevel = 0;
            AngularMomentum = 0.0;
            MagneticMoment = 0.0;
            Lifetime = double.PositiveInfinity;
            DecayChannels = new List<string>();
            InteractionProbability = 1.0;
            CoherenceTime = 1.0;
            CreatedAt = DateTime.Now;
            
            // Semantic properties
            SemanticCharge = Charge;
            SemanticMass = Mass;
            SemanticEnergy = Energy;
            SemanticSpin = Spin;
            SemanticMomentum = Momentum;
            
            // Advanced properties
            Stability = 1.0;
            Complexity = 1.0;
            InformationContent = 0.0;
            ProcessingPower = 1.0;
            
            // Contextual properties
            AmbiguityLevel = 0.0;
            ConfidenceLevel = 1.0;
            
            // Relativistic properties
            RelativisticMass = Mass;
            TimeDilation = 0.0;
            LengthContraction = 0.0;
            SpacetimeCurvature = 0.0;
            
            // Nuclear properties
            NuclearBindingEnergy = 0.0;
            HalfLife = double.PositiveInfinity;
            DecayMode = DecayType.Stable;
            IsRadioactive = false;
            
            // Optical properties
            RefractiveIndex = 1.0;
            AbsorptionCoefficient = 0.0;
            ScatteringCrossSection = 0.0;
            Polarization = 0.0;
            
            // Thermodynamic properties
            Temperature = 298.15; // Room temperature in Kelvin
            HeatCapacity = 1.0;
            Enthalpy = 0.0;
            GibbsFreeEnergy = 0.0;
        }

        /// <summary>
        /// Calculate advanced properties based on text and base properties
        /// </summary>
        public void CalculateAdvancedProperties()
        {
            if (string.IsNullOrEmpty(Text)) return;

            CalculateQuantumProperties();
            CalculateSemanticProperties();
            CalculateAdvancedPropertiesInternal();
            CalculateRelativisticProperties();
            CalculateNuclearProperties();
            CalculateOpticalProperties();
            CalculateThermodynamicProperties();
        }

        /// <summary>
        /// Calculate quantum properties
        /// </summary>
        private void CalculateQuantumProperties()
        {
            // Wave function based on text characteristics
            double realPart = Math.Cos(Text.Length * 0.1);
            double imagPart = Math.Sin(Text.Length * 0.1);
            WaveFunction = new ComplexNumber(realPart, imagPart);
            
            // Coherence length based on semantic consistency
            CoherenceLength = 1.0 / (1.0 + Entropy);
            
            // Frequency based on energy
            Frequency = Energy / (2.0 * Math.PI);
            
            // Wavelength based on momentum
            Wavelength = 2.0 * Math.PI / Math.Max(Momentum, 0.1);
            
            // Amplitude based on charge
            Amplitude = Math.Abs(Charge);
            
            // Phase based on position
            Phase = Position * 0.1;
            
            // Quantum state based on complexity
            if (Complexity > 2.0)
                QuantumState = QuantumState.Excited;
            else if (Complexity > 1.0)
                QuantumState = QuantumState.Superposition;
            else
                QuantumState = QuantumState.Ground;
        }

        /// <summary>
        /// Calculate semantic properties
        /// </summary>
        private void CalculateSemanticProperties()
        {
            // Semantic charge based on meaning
            SemanticCharge = Charge * (1.0 + SenseProbabilities.Count * 0.1);
            
            // Semantic mass based on information content
            SemanticMass = Mass * (1.0 + Math.Log(Text.Length + 1));
            
            // Semantic energy based on context
            SemanticEnergy = Energy * (1.0 + Context.Count * 0.05);
            
            // Semantic spin based on morphological complexity
            SemanticSpin = Spin * (1.0 + Morphemes.Count * 0.1);
            
            // Semantic momentum based on semantic mass and velocity
            double semanticVelocity = 1.0 + SemanticEnergy / SemanticMass;
            SemanticMomentum = SemanticMass * semanticVelocity;
            
            // Semantic fields based on text content
            DetermineSemanticFields();
        }

        /// <summary>
        /// Determine semantic fields for the word
        /// </summary>
        private void DetermineSemanticFields()
        {
            SemanticFields.Clear();
            
            if (Text.Length > 0)
            {
                // Add basic semantic fields based on text characteristics
                if (char.IsDigit(Text[0]))
                    SemanticFields.Add("Numeric");
                else if (char.IsLetter(Text[0]))
                {
                    SemanticFields.Add("Linguistic");
                    if (Text.Length > 5)
                        SemanticFields.Add("Complex");
                    if (Context.Any(c => c.Contains("math") || c.Contains("calc")))
                        SemanticFields.Add("Mathematical");
                    if (Context.Any(c => c.Contains("code") || c.Contains("program")))
                        SemanticFields.Add("Programming");
                }
                else
                    SemanticFields.Add("Symbolic");
            }
        }

        /// <summary>
        /// Calculate advanced internal properties
        /// </summary>
        private void CalculateAdvancedPropertiesInternal()
        {
            // Stability based on energy and charge balance
            Stability = Math.Exp(-Math.Abs(Energy - 1.0) - Math.Abs(Charge) / 2.0);
            
            // Complexity based on multiple factors
            Complexity = 1.0 + Text.Length * 0.1 + SenseProbabilities.Count * 0.2 + 
                         Morphemes.Count * 0.15 + Context.Count * 0.05;
            
            // Information content based on Shannon entropy
            InformationContent = -Text.GroupBy(c => c)
                .Select(g => (double)g.Count() / Text.Length)
                .Sum(p => p > 0 ? p * Math.Log(p) : 0);
            
            // Processing power based on complexity and energy
            ProcessingPower = Complexity * Energy;
            
            // Ambiguity level based on sense probabilities
            if (SenseProbabilities.Count > 0)
            {
                double maxProb = SenseProbabilities.Values.Max();
                AmbiguityLevel = 1.0 - maxProb;
            }
            
            // Confidence level based on stability and information content
            ConfidenceLevel = Stability * (1.0 - AmbiguityLevel);
        }

        /// <summary>
        /// Calculate relativistic properties
        /// </summary>
        private void CalculateRelativisticProperties()
        {
            double c = 299792458.0; // Speed of light in m/s (scaled for calculations)
            double v = Math.Min(Energy * 0.01, c * 0.99); // Velocity as fraction of c
            
            // Lorentz factor
            double gamma = 1.0 / Math.Sqrt(1.0 - (v * v) / (c * c));
            
            // Relativistic mass
            RelativisticMass = Mass * gamma;
            
            // Time dilation
            TimeDilation = gamma - 1.0;
            
            // Length contraction
            LengthContraction = 1.0 / gamma;
            
            // Spacetime curvature based on energy-momentum
            SpacetimeCurvature = (RelativisticMass * Energy) / (c * c);
        }

        /// <summary>
        /// Calculate nuclear properties
        /// </summary>
        private void CalculateNuclearProperties()
        {
            // Nuclear binding energy based on stability
            NuclearBindingEnergy = Stability * 10.0;
            
            // Half-life based on stability
            if (Stability > 0.9)
            {
                HalfLife = double.PositiveInfinity;
                DecayMode = DecayType.Stable;
                IsRadioactive = false;
            }
            else if (Stability > 0.7)
            {
                HalfLife = 1e6; // Long-lived
                DecayMode = DecayType.Alpha;
                IsRadioactive = true;
            }
            else if (Stability > 0.5)
            {
                HalfLife = 1e3; // Medium-lived
                DecayMode = DecayType.Beta;
                IsRadioactive = true;
            }
            else
            {
                HalfLife = 1.0; // Short-lived
                DecayMode = DecayType.Gamma;
                IsRadioactive = true;
            }
        }

        /// <summary>
        /// Calculate optical properties
        /// </summary>
        private void CalculateOpticalProperties()
        {
            // Refractive index based on density and complexity
            RefractiveIndex = 1.0 + Complexity * 0.1;
            
            // Absorption coefficient based on energy
            AbsorptionCoefficient = Energy * 0.01;
            
            // Scattering cross-section based on size
            ScatteringCrossSection = Math.PI * Math.Pow(Text.Length, 2) * 1e-20;
            
            // Polarization based on charge
            Polarization = Math.Abs(Charge) / 2.0;
        }

        /// <summary>
        /// Calculate thermodynamic properties
        /// </summary>
        private void CalculateThermodynamicProperties()
        {
            // Temperature based on energy
            Temperature = 298.15 + Energy * 10.0;
            
            // Heat capacity based on degrees of freedom
            HeatCapacity = 3.0 + Complexity * 0.5;
            
            // Entropy (already calculated in base class)
            
            // Enthalpy based on internal energy
            Enthalpy = Energy + Temperature * 0.001; // Simplified ideal gas approximation
            
            // Gibbs free energy
            GibbsFreeEnergy = Enthalpy - Temperature * Entropy * 0.001;
        }

        /// <summary>
        /// Create entanglement with another advanced atomic word
        /// </summary>
        public void CreateEntanglement(AdvancedAtomicWord partner)
        {
            if (partner == null || partner == this) return;
            
            if (!EntangledPartners.Contains(partner))
            {
                EntangledPartners.Add(partner);
                partner.EntangledPartners.Add(this);
                
                // Calculate entanglement strength
                double similarity = CalculateSimilarity(partner);
                EntanglementStrength = similarity;
                partner.EntanglementStrength = similarity;
                
                // Synchronize some quantum properties
                partner.Phase = (Phase + Math.PI) % (2 * Math.PI);
            }
        }

        /// <summary>
        /// Break entanglement with partner
        /// </summary>
        public void BreakEntanglement(AdvancedAtomicWord partner)
        {
            if (partner == null) return;
            
            EntangledPartners.Remove(partner);
            partner.EntangledPartners.Remove(this);
            EntanglementStrength = 0.0;
            partner.EntanglementStrength = 0.0;
        }

        /// <summary>
        /// Calculate quantum similarity with another advanced atomic word
        /// </summary>
        public double CalculateQuantumSimilarity(AdvancedAtomicWord other)
        {
            if (other == null) return 0.0;
            
            double similarity = CalculateSimilarity(other); // Base similarity
            
            // Quantum property similarity
            similarity += (1.0 - Math.Abs(WaveFunction.Real - other.WaveFunction.Real)) * 0.1;
            similarity += (1.0 - Math.Abs(WaveFunction.Imaginary - other.WaveFunction.Imaginary)) * 0.1;
            similarity += (1.0 - Math.Abs(Phase - other.Phase) / Math.PI) * 0.1;
            similarity += (1.0 - Math.Abs(Frequency - other.Frequency) / Math.Max(Frequency, other.Frequency)) * 0.1;
            
            return Math.Min(1.0, similarity);
        }

        /// <summary>
        /// Apply quantum transformation
        /// </summary>
        public void ApplyQuantumTransformation(QuantumOperation operation)
        {
            switch (operation)
            {
                case QuantumOperation.PhaseShift:
                    Phase = (Phase + Math.PI / 4) % (2 * Math.PI);
                    break;
                case QuantumOperation.AmplitudeScaling:
                    Amplitude *= 1.1;
                    break;
                case QuantumOperation.FrequencyModulation:
                    Frequency *= 1.05;
                    break;
                case QuantumOperation.CoherenceEnhancement:
                    CoherenceLength *= 1.1;
                    break;
                case QuantumOperation.EntanglementIncrease:
                    foreach (var partner in EntangledPartners)
                    {
                        EntanglementStrength = Math.Min(1.0, EntanglementStrength * 1.1);
                        partner.EntanglementStrength = EntanglementStrength;
                    }
                    break;
            }
            
            // Recalculate dependent properties
            CalculateAdvancedProperties();
        }

        /// <summary>
        /// Create a copy of this advanced atomic word
        /// </summary>
        public new AdvancedAtomicWord Clone()
        {
            var clone = new AdvancedAtomicWord(Text, Type, Language);
            
            // Copy base properties
            clone.Charge = Charge;
            clone.Mass = Mass;
            clone.Energy = Energy;
            clone.Spin = Spin;
            clone.Entropy = Entropy;
            clone.Momentum = Momentum;
            clone.Uncertainty = Uncertainty;
            clone.IsCollapsed = IsCollapsed;
            clone.SenseProbabilities = new Dictionary<string, double>(SenseProbabilities);
            clone.Position = Position;
            clone.SentenceIndex = SentenceIndex;
            clone.ParagraphIndex = ParagraphIndex;
            clone.Context = new List<string>(Context);
            clone.Stem = Stem;
            clone.Root = Root;
            clone.Morphemes = new List<string>(Morphemes);
            clone.Frequency = Frequency;
            clone.TfIdf = TfIdf;
            clone.SemanticSimilarity = SemanticSimilarity;
            
            // Copy advanced properties
            clone.WaveFunction = new ComplexNumber(WaveFunction.Real, WaveFunction.Imaginary);
            clone.CoherenceLength = CoherenceLength;
            clone.EntanglementStrength = EntanglementStrength;
            clone.QuantumState = QuantumState;
            clone.Phase = Phase;
            clone.Frequency = Frequency;
            clone.Wavelength = Wavelength;
            clone.Amplitude = Amplitude;
            clone.SemanticCharge = SemanticCharge;
            clone.SemanticMass = SemanticMass;
            clone.SemanticEnergy = SemanticEnergy;
            clone.SemanticSpin = SemanticSpin;
            clone.SemanticMomentum = SemanticMomentum;
            clone.SemanticFields = new List<string>(SemanticFields);
            clone.Stability = Stability;
            clone.Complexity = Complexity;
            clone.InformationContent = InformationContent;
            clone.ProcessingPower = ProcessingPower;
            clone.ContextualWeights = new Dictionary<string, double>(ContextualWeights);
            clone.PossibleMeanings = new List<string>(PossibleMeanings);
            clone.AmbiguityLevel = AmbiguityLevel;
            clone.ConfidenceLevel = ConfidenceLevel;
            clone.RelativisticMass = RelativisticMass;
            clone.TimeDilation = TimeDilation;
            clone.LengthContraction = LengthContraction;
            clone.SpacetimeCurvature = SpacetimeCurvature;
            clone.NuclearBindingEnergy = NuclearBindingEnergy;
            clone.HalfLife = HalfLife;
            clone.DecayMode = DecayMode;
            clone.IsRadioactive = IsRadioactive;
            clone.RefractiveIndex = RefractiveIndex;
            clone.AbsorptionCoefficient = AbsorptionCoefficient;
            clone.ScatteringCrossSection = ScatteringCrossSection;
            clone.Polarization = Polarization;
            clone.Temperature = Temperature;
            clone.HeatCapacity = HeatCapacity;
            clone.Enthalpy = Enthalpy;
            clone.GibbsFreeEnergy = GibbsFreeEnergy;
            
            // Note: EntangledPartners are not copied to avoid circular references
            
            return clone;
        }

        public override string ToString()
        {
            return $"{Text} (Q:{QuantumState}, S:{Stability:F2}, C:{ConfidenceLevel:F2})";
        }
    }

    /// <summary>
    /// Quantum states for advanced atomic words
    /// </summary>
    public enum QuantumState
    {
        Ground,
        Excited,
        Superposition,
        Entangled,
        Collapsed,
        Virtual,
        Antimatter
    }

    /// <summary>
    /// Decay types for radioactive words
    /// </summary>
    public enum DecayType
    {
        Stable,
        Alpha,
        Beta,
        Gamma,
        ElectronCapture,
        SpontaneousFission
    }

    /// <summary>
    /// Quantum operations
    /// </summary>
    public enum QuantumOperation
    {
        PhaseShift,
        AmplitudeScaling,
        FrequencyModulation,
        CoherenceEnhancement,
        EntanglementIncrease,
        StateCollapse,
        SuperpositionCreate
    }
}