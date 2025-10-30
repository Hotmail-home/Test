using System;
using System.Collections.Generic;
using System.Linq;
using AtomicLinguisticSystem.Core;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Physical models for linguistic analysis
    /// </summary>
    public static class PhysicalModels
    {
        /// <summary>
        /// Calculate gravitational force between two linguistic atoms
        /// </summary>
        public static double CalculateGravitationalForce(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            if (atom1 == null || atom2 == null || distance <= 0) return 0.0;
            
            // F = G * (m1 * m2) / r²
            const double G = 6.674e-11; // Gravitational constant (scaled for linguistic use)
            double force = G * (atom1.Mass * atom2.Mass) / (distance * distance);
            
            return force;
        }
        
        /// <summary>
        /// Calculate electromagnetic force between two charged linguistic atoms
        /// </summary>
        public static double CalculateElectromagneticForce(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            if (atom1 == null || atom2 == null || distance <= 0) return 0.0;
            
            // F = k * (q1 * q2) / r²
            const double k = 8.99e9; // Coulomb constant (scaled for linguistic use)
            double force = k * (atom1.Charge * atom2.Charge) / (distance * distance);
            
            return force;
        }
        
        /// <summary>
        /// Calculate strong nuclear force between adjacent linguistic atoms
        /// </summary>
        public static double CalculateStrongNuclearForce(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            if (atom1 == null || atom2 == null || distance <= 0) return 0.0;
            
            // Strong force decreases rapidly with distance
            const double strength = 100.0; // Arbitrary strength for linguistic use
            double force = strength * Math.Exp(-distance / 0.5); // Range of ~0.5 units
            
            return force;
        }
        
        /// <summary>
        /// Calculate weak nuclear force for semantic interactions
        /// </summary>
        public static double CalculateWeakNuclearForce(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            if (atom1 == null || atom2 == null || distance <= 0) return 0.0;
            
            // Weak force has very short range
            const double strength = 10.0; // Arbitrary strength for linguistic use
            double force = strength * Math.Exp(-distance / 0.1); // Range of ~0.1 units
            
            return force;
        }
        
        /// <summary>
        /// Calculate total interaction force between two atoms
        /// </summary>
        public static double CalculateTotalForce(LinguisticAtom atom1, LinguisticAtom atom2, double distance)
        {
            double gravitational = CalculateGravitationalForce(atom1, atom2, distance);
            double electromagnetic = CalculateElectromagneticForce(atom1, atom2, distance);
            double strong = CalculateStrongNuclearForce(atom1, atom2, distance);
            double weak = CalculateWeakNuclearForce(atom1, atom2, distance);
            
            return gravitational + electromagnetic + strong + weak;
        }
        
        /// <summary>
        /// Calculate potential energy of a linguistic atom in a field
        /// </summary>
        public static double CalculatePotentialEnergy(LinguisticAtom atom, double fieldStrength)
        {
            // U = -q * E (for electric field)
            return -atom.Charge * fieldStrength;
        }
        
        /// <summary>
        /// Calculate kinetic energy of a linguistic atom
        /// </summary>
        public static double CalculateKineticEnergy(LinguisticAtom atom, double velocity)
        {
            // KE = 0.5 * m * v²
            return 0.5 * atom.Mass * velocity * velocity;
        }
        
        /// <summary>
        /// Calculate momentum of a linguistic atom
        /// </summary>
        public static double CalculateMomentum(LinguisticAtom atom, double velocity)
        {
            // p = m * v
            return atom.Mass * velocity;
        }
    }
    
    /// <summary>
    /// Quantum mechanical models for linguistic analysis
    /// </summary>
    public static class QuantumModels
    {
        /// <summary>
        /// Calculate wave function for a linguistic atom
        /// </summary>
        public static ComplexNumber CalculateWaveFunction(LinguisticAtom atom, double position, double time)
        {
            // ψ(x,t) = A * exp(i(kx - ωt))
            double k = 2 * Math.PI / atom.Mass; // Wave number
            double omega = atom.Energy; // Angular frequency
            double amplitude = Math.Sqrt(atom.Energy); // Amplitude
            
            double phase = k * position - omega * time;
            return new ComplexNumber(amplitude * Math.Cos(phase), amplitude * Math.Sin(phase));
        }
        
        /// <summary>
        /// Calculate probability density for a linguistic atom
        /// </summary>
        public static double CalculateProbabilityDensity(LinguisticAtom atom, double position, double time)
        {
            ComplexNumber psi = CalculateWaveFunction(atom, position, time);
            return psi.MagnitudeSquared();
        }
        
        /// <summary>
        /// Calculate uncertainty principle for position and momentum
        /// </summary>
        public static double CalculateUncertainty(LinguisticAtom atom)
        {
            // Δx * Δp ≥ ℏ/2
            const double hbar = 1.054571817e-34; // Reduced Planck constant (scaled)
            
            // Position uncertainty based on entropy
            double deltaX = atom.Entropy;
            
            // Momentum uncertainty based on energy
            double deltaP = Math.Sqrt(2 * atom.Mass * atom.Energy);
            
            return deltaX * deltaP;
        }
        
        /// <summary>
        /// Calculate quantum entanglement between two linguistic atoms
        /// </summary>
        public static double CalculateEntanglement(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            if (atom1 == null || atom2 == null) return 0.0;
            
            // Calculate semantic similarity
            double semanticSimilarity = CalculateSemanticSimilarity(atom1, atom2);
            
            // Calculate quantum coherence
            double quantumCoherence = Math.Min(atom1.Energy, atom2.Energy) / Math.Max(atom1.Energy, atom2.Energy);
            
            // Calculate entanglement based on similarity and coherence
            double entanglement = semanticSimilarity * quantumCoherence;
            
            return Math.Max(0.0, Math.Min(1.0, entanglement));
        }
        
        /// <summary>
        /// Calculate quantum tunneling probability
        /// </summary>
        public static double CalculateTunnelingProbability(LinguisticAtom atom, double barrierHeight, double barrierWidth)
        {
            // Simplified WKB approximation
            double energy = atom.Energy;
            if (energy >= barrierHeight) return 1.0;
            
            double k = Math.Sqrt(2 * atom.Mass * (barrierHeight - energy));
            double transmission = Math.Exp(-2 * k * barrierWidth);
            
            return transmission;
        }
        
        /// <summary>
        /// Calculate quantum superposition state
        /// </summary>
        public static Dictionary<string, double> CalculateSuperposition(LinguisticAtom atom)
        {
            Dictionary<string, double> superposition = new Dictionary<string, double>();
            
            // Calculate probabilities for different senses
            if (atom.SenseProbabilities.Count > 0)
            {
                double totalProbability = atom.SenseProbabilities.Values.Sum();
                foreach (var sense in atom.SenseProbabilities)
                {
                    superposition[sense.Key] = sense.Value / totalProbability;
                }
            }
            else
            {
                // Default superposition if no senses defined
                superposition["literal"] = 0.7;
                superposition["metaphorical"] = 0.2;
                superposition["contextual"] = 0.1;
            }
            
            return superposition;
        }
        
        /// <summary>
        /// Calculate semantic similarity between two atoms
        /// </summary>
        private static double CalculateSemanticSimilarity(LinguisticAtom atom1, LinguisticAtom atom2)
        {
            if (atom1 == null || atom2 == null) return 0.0;
            
            double similarity = 0.0;
            
            // Text similarity
            if (atom1.Text == atom2.Text)
                similarity = 1.0;
            else if (atom1.Text.Contains(atom2.Text) || atom2.Text.Contains(atom1.Text))
                similarity = 0.5;
            else
                similarity = 0.1;
            
            // Type similarity
            if (atom1.Type == atom2.Type)
                similarity += 0.2;
            
            // Language similarity
            if (atom1.Language == atom2.Language)
                similarity += 0.1;
            
            return Math.Min(1.0, similarity);
        }
    }
    
    /// <summary>
    /// Relativistic models for linguistic analysis
    /// </summary>
    public static class RelativisticModels
    {
        /// <summary>
        /// Calculate time dilation for linguistic processing
        /// </summary>
        public static double CalculateTimeDilation(LinguisticMolecule molecule, double contextLength)
        {
            // γ = 1 / sqrt(1 - v²/c²)
            // Here we use context complexity as "velocity"
            double velocity = Math.Min(0.99, contextLength / 100.0); // Normalized velocity
            const double c = 1.0; // Speed of light (normalized)
            
            double gamma = 1.0 / Math.Sqrt(1 - (velocity * velocity) / (c * c));
            return gamma;
        }
        
        /// <summary>
        /// Calculate length contraction for linguistic structures
        /// </summary>
        public static double CalculateLengthContraction(LinguisticMolecule molecule, double processingSpeed)
        {
            // L = L₀ * sqrt(1 - v²/c²)
            double velocity = Math.Min(0.99, processingSpeed);
            const double c = 1.0; // Speed of light (normalized)
            
            double contraction = Math.Sqrt(1 - (velocity * velocity) / (c * c));
            return contraction;
        }
        
        /// <summary>
        /// Calculate relativistic energy of a linguistic molecule
        /// </summary>
        public static double CalculateRelativisticEnergy(LinguisticMolecule molecule)
        {
            // E = mc²
            const double c = 1.0; // Speed of light (normalized)
            return molecule.TotalMass * c * c;
        }
        
        /// <summary>
        /// Calculate spacetime curvature for linguistic context
        /// </summary>
        public static double CalculateSpacetimeCurvature(LinguisticMolecule molecule)
        {
            // Simplified curvature calculation based on mass-energy distribution
            double energyDensity = molecule.TotalEnergy / Math.Max(1, molecule.Atoms.Count);
            double curvature = energyDensity / 100.0; // Scaled curvature
            
            return curvature;
        }
        
        /// <summary>
        /// Calculate gravitational redshift for linguistic meaning
        /// </summary>
        public static double CalculateGravitationalRedshift(LinguisticAtom atom, double fieldStrength)
        {
            // z = Δλ/λ = GM/(rc²)
            // Simplified for linguistic use
            double redshift = atom.Mass * fieldStrength / 1000.0;
            return redshift;
        }
        
        /// <summary>
        /// Calculate frame dragging for linguistic context
        /// </summary>
        public static double CalculateFrameDragging(LinguisticMolecule molecule, double angularMomentum)
        {
            // Simplified Lense-Thirring effect
            double dragging = angularMomentum * molecule.TotalMass / 10000.0;
            return dragging;
        }
    }
    
    /// <summary>
    /// Golden ratio models for linguistic harmony
    /// </summary>
    public static class GoldenRatioModels
    {
        public const double Phi = 1.618033988749895; // Golden ratio
        public const double PhiSquared = 2.618033988749895; // φ²
        public const double InversePhi = 0.618033988749895; // 1/φ
        
        /// <summary>
        /// Calculate golden ratio balance for a linguistic molecule
        /// </summary>
        public static double CalculateGoldenBalance(LinguisticMolecule molecule)
        {
            if (molecule.Atoms.Count < 2) return 0.0;
            
            // Divide molecule into core and expansion
            int coreSize = (int)Math.Ceiling(molecule.Atoms.Count / PhiSquared);
            int expansionSize = molecule.Atoms.Count - coreSize;
            
            return expansionSize > 0 ? (double)molecule.Atoms.Count / coreSize : 0.0;
        }
        
        /// <summary>
        /// Optimize linguistic molecule for golden ratio
        /// </summary>
        public static LinguisticMolecule OptimizeForGoldenRatio(LinguisticMolecule molecule)
        {
            double currentRatio = CalculateGoldenBalance(molecule);
            double difference = Math.Abs(currentRatio - Phi);
            
            // If current ratio is close enough, no optimization needed
            if (difference < 0.1)
                return molecule;
            
            // Create optimized copy
            LinguisticMolecule optimized = new LinguisticMolecule
            {
                Type = molecule.Type,
                Language = molecule.Language,
                OriginalText = molecule.OriginalText,
                Atoms = new List<LinguisticAtom>(molecule.Atoms),
                Bonds = new List<LinguisticBond>(molecule.Bonds)
            };
            
            // In a real implementation, you would perform actual optimization here
            // For now, we'll just recalculate properties
            optimized.CalculateMolecularProperties();
            
            return optimized;
        }
        
        /// <summary>
        /// Calculate expressive harmony index
        /// </summary>
        public static double CalculateExpressiveHarmonyIndex(LinguisticMolecule molecule)
        {
            double goldenBalance = CalculateGoldenBalance(molecule);
            double stability = molecule.Stability;
            double bindingEnergy = molecule.CalculateTotalBindingEnergy();
            
            // Harmony = golden balance × stability × binding energy
            double harmony = goldenBalance * stability * Math.Log(1 + bindingEnergy);
            
            return harmony;
        }
        
        /// <summary>
        /// Calculate Fibonacci sequence for linguistic structure
        /// </summary>
        public static List<int> CalculateFibonacciSequence(int n)
        {
            List<int> fibonacci = new List<int>();
            if (n >= 1) fibonacci.Add(1);
            if (n >= 2) fibonacci.Add(1);
            
            for (int i = 2; i < n; i++)
            {
                fibonacci.Add(fibonacci[i - 1] + fibonacci[i - 2]);
            }
            
            return fibonacci;
        }
        
        /// <summary>
        /// Check if linguistic structure follows Fibonacci pattern
        /// </summary>
        public static bool FollowsFibonacciPattern(LinguisticMolecule molecule)
        {
            int atomCount = molecule.Atoms.Count;
            var fibonacci = CalculateFibonacciSequence(20);
            
            return fibonacci.Contains(atomCount);
        }
        
        /// <summary>
        /// Calculate golden angle for linguistic rotation
        /// </summary>
        public static double CalculateGoldenAngle()
        {
            return 137.5077640500378; // Golden angle in degrees
        }
        
        /// <summary>
        /// Calculate golden spiral parameters for linguistic growth
        /// </summary>
        public static (double a, double b) CalculateGoldenSpiral(LinguisticMolecule molecule)
        {
            // Golden spiral: r = a * e^(b*θ)
            double a = 1.0; // Initial radius
            double b = Math.Log(Phi) / (Math.PI / 2); // Growth rate
            
            return (a, b);
        }
    }
    
    /// <summary>
    /// Complex number for quantum calculations
    /// </summary>
    [Serializable]
    public class ComplexNumber
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }
        
        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }
        
        public double Magnitude()
        {
            return Math.Sqrt(Real * Real + Imaginary * Imaginary);
        }
        
        public double MagnitudeSquared()
        {
            return Real * Real + Imaginary * Imaginary;
        }
        
        // Compatibility properties
        public int Length => 1;
        
        // Indexer for compatibility - treats as single-element array
        public double this[int index]
        {
            get
            {
                return index switch
                {
                    0 => Real,
                    1 => Imaginary,
                    _ => throw new IndexOutOfRangeException("ComplexNumber only has indices 0 (Real) and 1 (Imaginary)")
                };
            }
            set
            {
                switch (index)
                {
                    case 0:
                        Real = value;
                        break;
                    case 1:
                        Imaginary = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException("ComplexNumber only has indices 0 (Real) and 1 (Imaginary)");
                }
            }
        }
        
        public double Phase()
        {
            return Math.Atan2(Imaginary, Real);
        }
        
        public ComplexNumber Conjugate()
        {
            return new ComplexNumber(Real, -Imaginary);
        }
        
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }
        
        public static ComplexNumber operator *(ComplexNumber a, double scalar)
        {
            return new ComplexNumber(a.Real * scalar, a.Imaginary * scalar);
        }
        
        public static ComplexNumber operator *(double scalar, ComplexNumber a)
        {
            return new ComplexNumber(a.Real * scalar, a.Imaginary * scalar);
        }
        
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }
        
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(
                a.Real * b.Real - a.Imaginary * b.Imaginary,
                a.Real * b.Imaginary + a.Imaginary * b.Real
            );
        }
        
        public override string ToString()
        {
            return $"{Real:F3} + {Imaginary:F3}i";
        }
    }
    
    /// <summary>
    /// Quantum states for linguistic particles
    /// </summary>
    public enum QuantumState
    {
        Ground,
        Excited,
        Superposition,
        Entangled,
        Virtual,
        Antimatter
    }

    /// <summary>
    /// Linguistic quantum field representation
    /// </summary>
    public class LinguisticQuantumField
    {
        public List<AdvancedAtomicWord> Particles { get; set; } = new List<AdvancedAtomicWord>();
        public double FieldStrength { get; set; }
        public double Intensity { get; set; }
        public double Coherence { get; set; }
        public double VacuumEnergy { get; set; }
        public List<FieldFluctuation> FieldFluctuations { get; set; } = new List<FieldFluctuation>();
        public List<VirtualParticle> VirtualParticles { get; set; } = new List<VirtualParticle>();
        public FieldTopology FieldTopology { get; set; }
        public GaugeSymmetry GaugeSymmetry { get; set; }
        public double RenormalizationFactor { get; set; }
        public ScalarField ScalarField { get; set; }
        public VectorField VectorField { get; set; }
        public TensorField TensorField { get; set; }
        public SpinorField SpinorField { get; set; }
        public GaugeField GaugeField { get; set; }
        public HiggsField HiggsField { get; set; }
    }

    /// <summary>
    /// Field fluctuation representation
    /// </summary>
    public class FieldFluctuation
    {
        public Position3D Position { get; set; }
        public double Amplitude { get; set; }
        public double Frequency { get; set; }
        public double Phase { get; set; }
        public double Lifetime { get; set; }
        public FluctuationType FluctuationType { get; set; }
    }

    /// <summary>
    /// Virtual particle representation
    /// </summary>
    public class VirtualParticle
    {
        public Position3D Position { get; set; }
        public Vector3D Momentum { get; set; }
        public double Energy { get; set; }
        public double Lifetime { get; set; }
        public VirtualParticleType ParticleType { get; set; }
        public bool Antiparticle { get; set; }
        public DateTime CreationTime { get; set; }
    }

    /// <summary>
    /// 3D Position
    /// </summary>
    public class Position3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

    /// <summary>
    /// 3D Vector
    /// </summary>
    public class Vector3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

    /// <summary>
    /// Scalar field representation
    /// </summary>
    public class ScalarField
    {
        public double Potential { get; set; }
        public List<double> FieldValues { get; set; } = new List<double>();
        public List<double> Gradient { get; set; } = new List<double>();
        public double Laplacian { get; set; }
    }

    /// <summary>
    /// Vector field representation
    /// </summary>
    public class VectorField
    {
        public List<Vector3D> Components { get; set; } = new List<Vector3D>();
        public double Divergence { get; set; }
        public Vector3D Curl { get; set; }
        public Vector3D Potential { get; set; }
    }

    /// <summary>
    /// Tensor field representation
    /// </summary>
    public class TensorField
    {
        public double[,] Components { get; set; }
        public double[,] Metric { get; set; }
        public double[,] Curvature { get; set; }
        public double[,] StressEnergy { get; set; }
    }

    /// <summary>
    /// Spinor field representation
    /// </summary>
    public class SpinorField
    {
        public List<ComplexNumber> Components { get; set; } = new List<ComplexNumber>();
        public ComplexNumber[,] DiracOperator { get; set; }
        public ComplexNumber[,] GammaMatrices { get; set; }
        public double Chirality { get; set; }
    }

    /// <summary>
    /// Gauge field representation
    /// </summary>
    public class GaugeField
    {
        public List<GaugeBoson> GaugeBosons { get; set; } = new List<GaugeBoson>();
        public double[,] FieldStrength { get; set; }
        public double[,] CovariantDerivative { get; set; }
        public double WilsonLoops { get; set; }
    }

    /// <summary>
    /// Higgs field representation
    /// </summary>
    public class HiggsField
    {
        public double VacuumExpectationValue { get; set; }
        public List<double> FieldExcitations { get; set; } = new List<double>();
        public Dictionary<string, double> MassGeneration { get; set; } = new Dictionary<string, double>();
        public bool SpontaneousSymmetryBreaking { get; set; }
    }

    /// <summary>
    /// Gauge boson representation
    /// </summary>
    public class GaugeBoson
    {
        public string Type { get; set; }
        public double Mass { get; set; }
        public double Charge { get; set; }
        public double Spin { get; set; }
    }

    /// <summary>
    /// Field topology enum
    /// </summary>
    public enum FieldTopology
    {
        Euclidean,
        Sphere,
        Torus,
        Hyperbolic
    }

    /// <summary>
    /// Gauge symmetry enum
    /// </summary>
    public enum GaugeSymmetry
    {
        U1,
        SU2,
        SU3,
        Custom
    }

    /// <summary>
    /// Fluctuation type enum
    /// </summary>
    public enum FluctuationType
    {
        Quantum,
        Thermal,
        Vacuum,
        Electromagnetic
    }

    /// <summary>
    /// Virtual particle type enum
    /// </summary>
    public enum VirtualParticleType
    {
        Photon,
        Gluon,
        W_Boson,
        Z_Boson,
        Higgs,
        Graviton
    }

    /// <summary>
    /// Particle interaction result
    /// </summary>
    public class ParticleInteractionResult
    {
        public List<ParticleInteraction> Interactions { get; set; } = new List<ParticleInteraction>();
        public double TotalEnergy { get; set; }
        public double TotalMomentum { get; set; }
        public double InteractionStrength { get; set; }
        public DateTime ProcessedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Particle interaction
    /// </summary>
    public class ParticleInteraction
    {
        public AdvancedAtomicWord Particle1 { get; set; }
        public AdvancedAtomicWord Particle2 { get; set; }
        public InteractionType Type { get; set; }
        public double Strength { get; set; }
        public double Distance { get; set; }
        public double Energy { get; set; }
    }

    /// <summary>
    /// Interaction type enum
    /// </summary>
    public enum InteractionType
    {
        Electromagnetic,
        Strong,
        Weak,
        Gravitational,
        Quantum,
        Semantic
    }

    /// <summary>
    /// Collapsed quantum state
    /// </summary>
    public class CollapsedQuantumState
    {
        public AdvancedAtomicWord OriginalParticle { get; set; }
        public QuantumState CollapsedState { get; set; }
        public double Probability { get; set; }
        public int Position { get; set; }
        public double Momentum { get; set; }
        public double Energy { get; set; }
        public double Spin { get; set; }
        public double Coherence { get; set; }
        public DateTime CollapseTime { get; set; }
        public MeasurementContext MeasurementContext { get; set; }
        public List<AdvancedAtomicWord> EntangledPartners { get; set; } = new List<AdvancedAtomicWord>();
        public List<DecoherenceChannel> DecoherenceChannels { get; set; } = new List<DecoherenceChannel>();
        public ContextualMeaning ContextualMeaning { get; set; }
        
        // Additional properties for compatibility
        public int AtomIndex { get; set; }
        public string OriginalWord { get; set; } = string.Empty;
        public string CollapsedWord { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Measurement context enum
    /// </summary>
    public enum MeasurementContext
    {
        Laboratory,
        HighEnergy,
        QuantumVacuum,
        DenseMedium,
        Biological
    }

    /// <summary>
    /// Decoherence channel
    /// </summary>
    public class DecoherenceChannel
    {
        public DecoherenceType Type { get; set; }
        public double Rate { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Decoherence type enum
    /// </summary>
    public enum DecoherenceType
    {
        Environmental,
        Thermal,
        Quantum,
        Measurement
    }

    /// <summary>
    /// Contextual meaning
    /// </summary>
    public class ContextualMeaning
    {
        public string Word { get; set; }
        public double ContextualInfluence { get; set; }
        public double SemanticCoherence { get; set; }
        public double PragmaticRelevance { get; set; }
        public string Meaning { get; set; }
        public double Confidence { get; set; }
    }

    /// <summary>
    /// Semantic gravity field
    /// </summary>
    public class SemanticGravityField
    {
        public double[,] GravityMatrix { get; set; }
        public List<SemanticSource> Sources { get; set; } = new List<SemanticSource>();
        public double FieldStrength { get; set; }
        public DateTime CalculatedAt { get; set; } = DateTime.Now;
        
        // Additional properties for compatibility
        public double[] CenterOfMass { get; set; } = new double[3];
        public double[,] Gradient { get; set; }
        public double[,] Potential { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Semantic source
    /// </summary>
    public class SemanticSource
    {
        public string Word { get; set; }
        public Position3D Position { get; set; }
        public double Mass { get; set; }
        public double SemanticWeight { get; set; }
    }

    /// <summary>
    /// Quantum field result from linguistic processing
    /// </summary>
    public class QuantumFieldResult
    {
        public string OriginalText { get; set; }
        public LinguisticQuantumField QuantumField { get; set; }
        public ParticleInteractionResult ParticleInteractions { get; set; }
        public List<CollapsedQuantumState> CollapsedStates { get; set; }
        public SemanticGravityField GravityField { get; set; }
        public List<AdvancedAtomicWord> Particles { get; set; } = new List<AdvancedAtomicWord>();
        public double CoherenceLevel { get; set; }
        public double FieldStrength { get; set; }
        public double[,] EntanglementMatrix { get; set; }
        public TimeSpan ProcessingTime { get; set; }
        public DateTime ProcessedAt { get; set; }
    }
}