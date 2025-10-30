using System;
using System.Collections.Generic;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Quantum processing result
    /// </summary>
    [Serializable]
    public class QuantumProcessingResult
    {
        public bool Success { get; set; }
        public double Confidence { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; } = DateTime.Now;
        public QuantumStateData StateData { get; set; } = new QuantumStateData();
        public List<QuantumEntanglement> Entanglements { get; set; } = new List<QuantumEntanglement>();
        public List<QuantumSuperposition> Superpositions { get; set; } = new List<QuantumSuperposition>();
        public DensityMatrix DensityMatrix { get; set; } = new DensityMatrix();
        public List<BellState> BellStates { get; set; } = new List<BellState>();
        public Exception Error { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
        
        // Additional properties needed by QuantumModule
        public LinguisticMolecule OriginalMolecule { get; set; }
        public LinguisticMolecule ProcessedMolecule { get; set; }
        public List<QuantumStateData> QuantumStates { get; set; } = new List<QuantumStateData>();
        public List<DensityMatrix> DensityMatrices { get; set; } = new List<DensityMatrix>();
        public double QuantumCoherence { get; set; }
        public double Coherence { get; set; }
        public double QuantumFidelity { get; set; }
        public double VonNeumannEntropy { get; set; }
        public TimeSpan ProcessingTime { get; set; }
    }

    /// <summary>
    /// Quantum state data
    /// </summary>
    [Serializable]
    public class QuantumStateData
    {
        public ComplexNumber Amplitude { get; set; } = new ComplexNumber(1.0, 0.0);
        public ComplexNumber Phase { get; set; } = new ComplexNumber(0.0, 0.0);
        public double Probability { get; set; } = 1.0;
        public QuantumState State { get; set; } = QuantumState.Ground;
        public double Energy { get; set; }
        public double Momentum { get; set; }
        public double Spin { get; set; } = 0.5;
        public bool IsCollapsed { get; set; } = true;
        public DateTime CollapsedAt { get; set; }
        public string Text { get; set; } = string.Empty;
        
        // Additional properties needed by QuantumModule
        public int AtomIndex { get; set; }
        public double Uncertainty { get; set; }
        public ComplexNumber[] WaveFunction { get; set; }
        public double[] EnergyLevels { get; set; }
        public ComplexNumber[,] DensityMatrix { get; set; }
        public double Purity { get; set; }
        public ComplexNumber[] StateVector { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Quantum entanglement between particles
    /// </summary>
    [Serializable]
    public class QuantumEntanglement
    {
        public string Particle1Id { get; set; } = string.Empty;
        public string Particle2Id { get; set; } = string.Empty;
        public double Strength { get; set; }
        public EntanglementType Type { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public double Coherence { get; set; } = 1.0;
        public Dictionary<string, object> Properties { get; set; } = new Dictionary<string, object>();
        
        // Additional properties needed by QuantumModule
        public int Atom1Index { get; set; }
        public int Atom2Index { get; set; }
    }

    /// <summary>
    /// Quantum superposition state
    /// </summary>
    [Serializable]
    public class QuantumSuperposition
    {
        public List<QuantumState> States { get; set; } = new List<QuantumState>();
        public List<double> Probabilities { get; set; } = new List<double>();
        public bool IsCollapsed { get; set; } = false;
        public QuantumState CollapsedState { get; set; }
        public DateTime CollapsedAt { get; set; }
        public double Coherence { get; set; } = 1.0;
        
        // Additional properties needed by QuantumModule
        public int AtomIndex { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Density matrix for quantum systems
    /// </summary>
    [Serializable]
    public class DensityMatrix
    {
        public ComplexNumber[,] Matrix { get; set; } = new ComplexNumber[2, 2];
        public int Dimension { get; set; } = 2;
        public double Trace { get; set; } = 1.0;
        public double Purity { get; set; } = 1.0;
        public double VonNeumannEntropy { get; set; } = 0.0;
        public bool IsPure { get; set; } = true;
        public bool IsMixed { get; set; } = false;
        
        // Additional properties needed by QuantumModule
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Bell state for quantum entanglement
    /// </summary>
    [Serializable]
    public class BellState
    {
        public BellStateType Type { get; set; }
        public ComplexNumber[,] StateVector { get; set; } = new ComplexNumber[2, 2];
        public double EntanglementEntropy { get; set; } = 1.0;
        public bool IsMaximallyEntangled { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
        
        // Additional properties needed by QuantumModule
        public int Atom1Index { get; set; }
        public int Atom2Index { get; set; }
        public double Concurrence { get; set; }
        public double EntropyOfEntanglement { get; set; }
    }

    /// <summary>
    /// Types of quantum entanglement
    /// </summary>
    public enum EntanglementType
    {
        Simple,
        Complex,
        Semantic,
        Syntactic,
        Phonological,
        Conceptual,
        Triplet,
        Singlet
    }

    /// <summary>
    /// Types of Bell states
    /// </summary>
    public enum BellStateType
    {
        PhiPlus,
        PhiMinus,
        PsiPlus,
        PsiMinus
    }

    /// <summary>
    /// Quantum distance result
    /// </summary>
    [Serializable]
    public class QuantumDistanceResult
    {
        public double Distance { get; set; }
        public double Fidelity { get; set; }
        public double Overlap { get; set; }
        public bool IsWithinThreshold { get; set; }
        public DateTime CalculatedAt { get; set; } = DateTime.Now;
        public string Method { get; set; } = string.Empty;
        public Dictionary<string, double> Metrics { get; set; } = new Dictionary<string, double>();
        
        // Additional properties needed by QuantumModule
        public double TraceDistance { get; set; }
        public double HilbertSchmidtDistance { get; set; }
        public double BuresDistance { get; set; }
        public double TotalDistance { get; set; }
    }

    /// <summary>
    /// Quantum field result
    /// </summary>
    [Serializable]
    public class QuantumFieldSimulationResult
    {
        public bool Success { get; set; }
        public double FieldStrength { get; set; }
        public ComplexNumber[,] FieldMatrix { get; set; }
        public double VacuumEnergy { get; set; }
        public List<VirtualParticle> VirtualParticles { get; set; } = new List<VirtualParticle>();
        public FieldTopology Topology { get; set; }
        public GaugeSymmetry Symmetry { get; set; }
        public DateTime ProcessedAt { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
        
        // Additional properties for processing
        public TimeSpan ProcessingTime { get; set; }
        public double CoherenceLevel { get; set; }
        public List<CollapsedQuantumState> CollapsedStates { get; set; } = new List<CollapsedQuantumState>();
        public ParticleInteractionResult ParticleInteractions { get; set; }
        public SemanticGravityField GravityField { get; set; }
        public string OriginalText { get; set; } = string.Empty;
    }

    /// <summary>
    /// Virtual particle in quantum field
    /// </summary>
    [Serializable]
    public class VirtualParticle
    {
        public string Type { get; set; } = string.Empty;
        public double Energy { get; set; }
        public double Momentum { get; set; }
        public double Lifetime { get; set; }
        public ComplexNumber Amplitude { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Field topology
    /// </summary>
    public enum FieldTopology
    {
        Flat,
        Curved,
        Toroidal,
        Spherical,
        Hyperbolic
    }

    /// <summary>
    /// Gauge symmetry
    /// </summary>
    public enum GaugeSymmetry
    {
        U1,
        SU2,
        SU3,
        None,
        Custom
    }

    /// <summary>
    /// Field fluctuation
    /// </summary>
    [Serializable]
    public class FieldFluctuation
    {
        public double Amplitude { get; set; }
        public double Frequency { get; set; }
        public ComplexNumber Phase { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Location { get; set; } = string.Empty;
    }

    /// <summary>
    /// Linguistic quantum field
    /// </summary>
    [Serializable]
    public class LinguisticQuantumField
    {
        public ComplexNumber[,] Field { get; set; } = new ComplexNumber[100, 100];
        public double VacuumEnergy { get; set; }
        public List<VirtualParticle> VirtualParticles { get; set; } = new List<VirtualParticle>();
        public FieldTopology Topology { get; set; }
        public GaugeSymmetry Symmetry { get; set; }
        public double FieldStrength { get; set; }
        public List<FieldFluctuation> Fluctuations { get; set; } = new List<FieldFluctuation>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Language { get; set; } = string.Empty;
        public Dictionary<string, object> Properties { get; set; } = new Dictionary<string, object>();
    }

    /// <summary>
    /// Quantum information
    /// </summary>
    [Serializable]
    public class QuantumInformation
    {
        public double Entropy { get; set; }
        public double MutualInformation { get; set; }
        public double Fidelity { get; set; }
        public double Concurrence { get; set; }
        public double Purity { get; set; }
        public double Coherence { get; set; }
        public DateTime MeasuredAt { get; set; } = DateTime.Now;
        public Dictionary<string, double> Metrics { get; set; } = new Dictionary<string, double>();
    }

    /// <summary>
    /// Classical information extracted from quantum state
    /// </summary>
    [Serializable]
    public class ClassicalInformation
    {
        public string Text { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public string Meaning { get; set; } = string.Empty;
        public string Context { get; set; } = string.Empty;
        public DateTime ExtractedAt { get; set; } = DateTime.Now;
        public Dictionary<string, object> Properties { get; set; } = new Dictionary<string, object>();
    }

    /// <summary>
    /// Semantic resolution result
    /// </summary>
    [Serializable]
    public class SemanticResolution
    {
        public string OriginalAmbiguity { get; set; } = string.Empty;
        public string ResolvedMeaning { get; set; } = string.Empty;
        public double ResolutionConfidence { get; set; }
        public List<string> AlternativeMeanings { get; set; } = new List<string>();
        public DateTime ResolvedAt { get; set; } = DateTime.Now;
        public string ResolutionMethod { get; set; } = string.Empty;
    }

    /// <summary>
    /// Contextual meaning
    /// </summary>
    [Serializable]
    public class ContextualMeaning
    {
        public string BaseMeaning { get; set; } = string.Empty;
        public string ContextualModification { get; set; } = string.Empty;
        public string FinalMeaning { get; set; } = string.Empty;
        public double ContextualInfluence { get; set; }
        public List<string> ContextualFactors { get; set; } = new List<string>();
        public DateTime DeterminedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Decoherence channel
    /// </summary>
    [Serializable]
    public class DecoherenceChannel
    {
        public string Type { get; set; } = string.Empty;
        public double Strength { get; set; }
        public double Rate { get; set; }
        public DateTime ActiveSince { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public Dictionary<string, object> Properties { get; set; } = new Dictionary<string, object>();
    }

    /// <summary>
    /// Particle interaction result
    /// </summary>
    [Serializable]
    public class ParticleInteractionResult
    {
        public bool Success { get; set; }
        public double InteractionStrength { get; set; }
        public List<ParticleInteraction> Interactions { get; set; } = new List<ParticleInteraction>();
        public DateTime ProcessedAt { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
    }

    /// <summary>
    /// Individual particle interaction
    /// </summary>
    [Serializable]
    public class ParticleInteraction
    {
        public string Particle1Id { get; set; } = string.Empty;
        public string Particle2Id { get; set; } = string.Empty;
        public double Strength { get; set; }
        public string InteractionType { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; } = DateTime.Now;
        public Dictionary<string, double> Properties { get; set; } = new Dictionary<string, double>();
    }

  }