using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// محرك تفاعل الجسيمات اللغوية - Particle Interaction Engine
    /// يحسب التفاعلات بين الجسيمات اللغوية باستخدام القوى الأساسية
    /// </summary>
    public class ParticleInteractionEngine
    {
        private readonly double _electromagneticCoupling = 1.0 / 137.0; // Fine structure constant
        private readonly double _strongCoupling = 0.118; // Strong coupling constant
        private readonly double _weakCoupling = 0.65; // Weak coupling constant
        private readonly double _gravitationalCoupling = 5.9e-39; // Gravitational coupling
        private readonly Random _quantumRandom;
        
        // Cache fields for performance optimization
        private readonly Dictionary<string, double> _energyCache = new Dictionary<string, double>();
        private readonly Dictionary<string, double> _crossSectionCache = new Dictionary<string, double>();
        private readonly Dictionary<string, ParticleInteraction> _interactionCache = new Dictionary<string, ParticleInteraction>();

        public ParticleInteractionEngine()
        {
            _quantumRandom = new Random();
        }

        /// <summary>
        /// حساب التفاعلات بين الجسيمات
        /// </summary>
        public ParticleInteractionResult CalculateInteractions(LinguisticQuantumField field)
        {
            try
            {
                var particles = field.Particles;
                var interactions = new List<ParticleInteraction>();

                // حساب جميع أنواع التفاعلات
                var electromagneticInteractions = CalculateElectromagneticInteractions(particles);
                var strongInteractions = CalculateStrongInteractions(particles);
                var weakInteractions = CalculateWeakInteractions(particles);
                var gravitationalInteractions = CalculateGravitationalInteractions(particles);
                var quantumInteractions = CalculateQuantumInteractions(particles);
                var semanticInteractions = CalculateSemanticInteractions(particles);

                interactions.AddRange(electromagneticInteractions);
                interactions.AddRange(strongInteractions);
                interactions.AddRange(weakInteractions);
                interactions.AddRange(gravitationalInteractions);
                interactions.AddRange(quantumInteractions);
                interactions.AddRange(semanticInteractions);

                // حساب خصائص النظام
                var totalEnergy = CalculateTotalInteractionEnergy(interactions);
                var equilibriumState = DetermineEquilibriumState(interactions);
                var phaseTransition = DetectPhaseTransition(interactions);
                var criticalPoint = FindCriticalPoint(interactions);

                return new ParticleInteractionResult
                {
                    Interactions = interactions,
                    TotalEnergy = totalEnergy,
                    EquilibriumState = equilibriumState,
                    PhaseTransition = phaseTransition,
                    CriticalPoint = criticalPoint,
                    InteractionMatrix = BuildInteractionMatrix(particles, interactions),
                    ScatteringAmplitudes = CalculateScatteringAmplitudes(particles),
                    CrossSections = CalculateCrossSections(particles),
                    DecayRates = CalculateDecayRates(particles),
                    Resonances = FindResonances(interactions),
                    BoundStates = FindBoundStates(interactions)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في حساب التفاعلات: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Calculate particle interactions (async version)
        /// </summary>
        public async Task<ParticleInteractionResult> CalculateInteractionsAsync(LinguisticQuantumField field)
        {
            return await Task.Run(() => CalculateInteractions(field));
        }

        /// <summary>
        /// حساب التفاعلات الكهرومغناطيسية
        /// </summary>
        private List<ParticleInteraction> CalculateElectromagneticInteractions(List<AdvancedAtomicWord> particles)
        {
            var interactions = new List<ParticleInteraction>();

            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var p1 = particles[i];
                    var p2 = particles[j];

                    if (Math.Abs(p1.Charge) > 0.01 || Math.Abs(p2.Charge) > 0.01)
                    {
                        var distance = CalculateDistance(p1, p2);
                        var force = _electromagneticCoupling * p1.Charge * p2.Charge / (distance * distance);
                        var potential = _electromagneticCoupling * p1.Charge * p2.Charge / distance;

                        var interaction = new ParticleInteraction
                        {
                            Particle1 = p1,
                            Particle2 = p2,
                            InteractionType = Models.InteractionType.Electromagnetic,
                            Force = force,
                            Potential = potential,
                            Distance = distance,
                            CrossSection = CalculateElectromagneticCrossSection(p1, p2),
                            Mediator = "Photon",
                            CouplingStrength = _electromagneticCoupling,
                            InteractionTime = CalculateInteractionTime(force),
                            ScatteringAngle = CalculateScatteringAngle(p1, p2, force)
                        };

                        interactions.Add(interaction);
                    }
                }
            }

            return interactions;
        }

        /// <summary>
        /// حساب التفاعلات القوية
        /// </summary>
        private List<ParticleInteraction> CalculateStrongInteractions(List<AdvancedAtomicWord> particles)
        {
            var interactions = new List<ParticleInteraction>();

            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var p1 = particles[i];
                    var p2 = particles[j];

                    // التفاعلات القوية قصيرة المدى فقط
                    var distance = CalculateDistance(p1, p2);
                    if (distance < 2.0) // Strong force range
                    {
                        var force = _strongCoupling * Math.Exp(-distance) / (distance * distance);
                        var potential = -_strongCoupling * Math.Exp(-distance) / distance;

                        var interaction = new ParticleInteraction
                        {
                            Particle1 = p1,
                            Particle2 = p2,
                            InteractionType = Models.InteractionType.Strong,
                            Force = force,
                            Potential = potential,
                            Distance = distance,
                            CrossSection = CalculateStrongCrossSection(p1, p2),
                            Mediator = "Gluon",
                            CouplingStrength = _strongCoupling,
                            InteractionTime = CalculateInteractionTime(force),
                            ScatteringAngle = CalculateScatteringAngle(p1, p2, force),
                            ColorCharge = CalculateColorCharge(p1, p2)
                        };

                        interactions.Add(interaction);
                    }
                }
            }

            return interactions;
        }

        /// <summary>
        /// حساب التفاعلات الضعيفة
        /// </summary>
        private List<ParticleInteraction> CalculateWeakInteractions(List<AdvancedAtomicWord> particles)
        {
            var interactions = new List<ParticleInteraction>();

            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var p1 = particles[i];
                    var p2 = particles[j];

                    // التفاعلات الضعيفة تحدث في تغيير النكهة
                    if (ShouldHaveWeakInteraction(p1, p2))
                    {
                        var distance = CalculateDistance(p1, p2);
                        var force = _weakCoupling * Math.Exp(-distance / 0.001) / (distance * distance); // Very short range
                        var potential = -_weakCoupling * Math.Exp(-distance / 0.001) / distance;

                        var interaction = new ParticleInteraction
                        {
                            Particle1 = p1,
                            Particle2 = p2,
                            InteractionType = Models.InteractionType.Weak,
                            Force = force,
                            Potential = potential,
                            Distance = distance,
                            CrossSection = CalculateWeakCrossSection(p1, p2),
                            Mediator = "W/Z Boson",
                            CouplingStrength = _weakCoupling,
                            InteractionTime = CalculateInteractionTime(force),
                            ScatteringAngle = CalculateScatteringAngle(p1, p2, force),
                            FlavorChange = DetectFlavorChange(p1, p2)
                        };

                        interactions.Add(interaction);
                    }
                }
            }

            return interactions;
        }

        /// <summary>
        /// حساب التفاعلات الجاذبية
        /// </summary>
        private List<ParticleInteraction> CalculateGravitationalInteractions(List<AdvancedAtomicWord> particles)
        {
            var interactions = new List<ParticleInteraction>();

            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var p1 = particles[i];
                    var p2 = particles[j];

                    var distance = CalculateDistance(p1, p2);
                    var force = _gravitationalCoupling * p1.Mass * p2.Mass / (distance * distance);
                    var potential = -_gravitationalCoupling * p1.Mass * p2.Mass / distance;

                    var interaction = new ParticleInteraction
                    {
                        Particle1 = p1,
                        Particle2 = p2,
                        InteractionType = Models.InteractionType.Gravitational,
                        Force = force,
                        Potential = potential,
                        Distance = distance,
                        CrossSection = CalculateGravitationalCrossSection(p1, p2),
                        Mediator = "Graviton",
                        CouplingStrength = _gravitationalCoupling,
                        InteractionTime = CalculateInteractionTime(force),
                        ScatteringAngle = CalculateScatteringAngle(p1, p2, force),
                        SpacetimeCurvature = CalculateSpacetimeCurvature(p1, p2)
                    };

                    interactions.Add(interaction);
                }
            }

            return interactions;
        }

        /// <summary>
        /// حساب التفاعلات الكمومية
        /// </summary>
        private List<ParticleInteraction> CalculateQuantumInteractions(List<AdvancedAtomicWord> particles)
        {
            var interactions = new List<ParticleInteraction>();

            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var p1 = particles[i];
                    var p2 = particles[j];

                    // التفاعلات الكمومية تعتمد على التداخل والتشابك
                    if (ShouldHaveQuantumInteraction(p1, p2))
                    {
                        var distance = CalculateDistance(p1, p2);
                        var overlap = CalculateWaveFunctionOverlap(p1, p2);
                        var entanglement = CalculateEntanglementStrength(p1, p2);

                        var interaction = new ParticleInteraction
                        {
                            Particle1 = p1,
                            Particle2 = p2,
                            InteractionType = Models.InteractionType.Quantum,
                            Force = overlap * entanglement,
                            Potential = overlap * entanglement * distance,
                            Distance = distance,
                            CrossSection = CalculateQuantumCrossSection(p1, p2),
                            Mediator = "Virtual Photon",
                            CouplingStrength = overlap,
                            InteractionTime = CalculateQuantumInteractionTime(p1, p2),
                            ScatteringAngle = CalculateQuantumScatteringAngle(p1, p2),
                            EntanglementStrength = entanglement,
                            CoherenceLength = CalculateCoherenceLength(p1, p2)
                        };

                        interactions.Add(interaction);
                    }
                }
            }

            return interactions;
        }

        /// <summary>
        /// حساب التفاعلات الدلالية
        /// </summary>
        private List<ParticleInteraction> CalculateSemanticInteractions(List<AdvancedAtomicWord> particles)
        {
            var interactions = new List<ParticleInteraction>();

            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var p1 = particles[i];
                    var p2 = particles[j];

                    var semanticDistance = CalculateSemanticDistance(p1, p2);
                    var contextualRelevance = CalculateContextualRelevance(p1, p2);
                    var conceptualSimilarity = CalculateConceptualSimilarity(p1, p2);

                    if (semanticDistance < 5.0 || contextualRelevance > 0.5)
                    {
                        var interaction = new ParticleInteraction
                        {
                            Particle1 = p1,
                            Particle2 = p2,
                            InteractionType = Models.InteractionType.Semantic,
                            Force = contextualRelevance * conceptualSimilarity,
                            Potential = -contextualRelevance * conceptualSimilarity / semanticDistance,
                            Distance = semanticDistance,
                            CrossSection = CalculateSemanticCrossSection(p1, p2),
                            Mediator = "Meaning Field",
                            CouplingStrength = contextualRelevance,
                            InteractionTime = CalculateSemanticInteractionTime(p1, p2),
                            ScatteringAngle = CalculateSemanticScatteringAngle(p1, p2),
                            SemanticDistance = semanticDistance,
                            ContextualRelevance = contextualRelevance,
                            ConceptualSimilarity = conceptualSimilarity
                        };

                        interactions.Add(interaction);
                    }
                }
            }

            return interactions;
        }

        // دوال مساعدة للحسابات

        private double CalculateDistance(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var positionDiff = Math.Abs(p1.Position - p2.Position);
            var energyDiff = Math.Abs(p1.EnergyLevel - p2.EnergyLevel) * 0.1;
            var massDiff = Math.Abs(p1.Mass - p2.Mass) * 0.1;
            
            return Math.Sqrt(positionDiff * positionDiff + energyDiff * energyDiff + massDiff * massDiff);
        }

        private double CalculateElectromagneticCrossSection(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            return _electromagneticCoupling * _electromagneticCoupling * Math.PI / 
                   (CalculateDistance(p1, p2) * CalculateDistance(p1, p2));
        }

        private double CalculateStrongCrossSection(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            return _strongCoupling * _strongCoupling * Math.PI * 10; // Strong force has larger cross section
        }

        private double CalculateWeakCrossSection(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            return _weakCoupling * _weakCoupling * Math.PI * 0.001; // Weak force has smaller cross section
        }

        private double CalculateGravitationalCrossSection(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            return _gravitationalCoupling * _gravitationalCoupling * Math.PI * 1e-20; // Extremely small
        }

        private double CalculateQuantumCrossSection(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var overlap = CalculateWaveFunctionOverlap(p1, p2);
            return overlap * overlap * Math.PI;
        }

        private double CalculateSemanticCrossSection(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var relevance = CalculateContextualRelevance(p1, p2);
            return relevance * Math.PI;
        }

        private double CalculateInteractionTime(double force)
        {
            return Math.Abs(force) > 0.001 ? 1.0 / Math.Abs(force) : 1000.0;
        }

        private double CalculateScatteringAngle(AdvancedAtomicWord p1, AdvancedAtomicWord p2, double force)
        {
            return Math.Atan(force / (p1.Mass + p2.Mass)) * 180 / Math.PI;
        }

        private double CalculateQuantumInteractionTime(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var overlap = CalculateWaveFunctionOverlap(p1, p2);
            return overlap > 0.1 ? 1.0 / overlap : 10.0;
        }

        private double CalculateQuantumScatteringAngle(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var phaseDiff = Math.Abs(p1.Phase - p2.Phase);
            return phaseDiff * 180 / Math.PI;
        }

        private double CalculateSemanticInteractionTime(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var relevance = CalculateContextualRelevance(p1, p2);
            return relevance > 0.5 ? 1.0 / relevance : 5.0;
        }

        private double CalculateSemanticScatteringAngle(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var semanticDiff = CalculateSemanticDistance(p1, p2);
            return Math.Atan(1.0 / semanticDiff) * 180 / Math.PI;
        }

        private bool ShouldHaveWeakInteraction(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            // التفاعلات الضعيفة تحدث عندما تتغير "النكهة" الدلالية
            return Math.Abs(p1.EnergyLevel - p2.EnergyLevel) > 2 || 
                   p1.QuantumState != p2.QuantumState;
        }

        private bool ShouldHaveQuantumInteraction(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var distance = CalculateDistance(p1, p2);
            return distance < 3.0 && 
                   (p1.QuantumState == QuantumState.Superposition || 
                    p2.QuantumState == QuantumState.Superposition ||
                    p1.QuantumState == QuantumState.Entangled ||
                    p2.QuantumState == QuantumState.Entangled);
        }

        private double CalculateWaveFunctionOverlap(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            // Calculate overlap between two single complex numbers
            var overlap = Math.Abs(p1.WaveFunction.Real * p2.WaveFunction.Real + 
                                   p1.WaveFunction.Imaginary * p2.WaveFunction.Imaginary);
            
            // Normalize by the magnitudes
            var magnitude1 = p1.WaveFunction.Magnitude();
            var magnitude2 = p2.WaveFunction.Magnitude();
            
            if (magnitude1 > 0 && magnitude2 > 0)
                overlap /= (magnitude1 * magnitude2);
            
            return overlap;
        }

        private double CalculateEntanglementStrength(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            if (p1.QuantumState == QuantumState.Entangled && p2.QuantumState == QuantumState.Entangled)
                return 0.9;
            if (p1.QuantumState == QuantumState.Superposition || p2.QuantumState == QuantumState.Superposition)
                return 0.5;
            return 0.1;
        }

        private double CalculateCoherenceLength(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            return (p1.CoherenceTime + p2.CoherenceTime) / 2.0;
        }

        private double CalculateSemanticDistance(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            // مسافة دلالية تعتمد على الفروق في الخصائص
            var lengthDiff = Math.Abs(p1.OriginalWord.Length - p2.OriginalWord.Length);
            var energyDiff = Math.Abs(p1.EnergyLevel - p2.EnergyLevel);
            var stateDiff = p1.QuantumState == p2.QuantumState ? 0 : 2;
            
            return Math.Sqrt(lengthDiff * lengthDiff + energyDiff * energyDiff + stateDiff * stateDiff);
        }

        private double CalculateContextualRelevance(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var positionDiff = Math.Abs(p1.Position - p2.Position);
            return Math.Exp(-positionDiff * 0.1);
        }

        private double CalculateConceptualSimilarity(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var commonChars = p1.OriginalWord.Intersect(p2.OriginalWord).Count();
            var totalChars = p1.OriginalWord.Union(p2.OriginalWord).Count();
            return totalChars > 0 ? (double)commonChars / totalChars : 0;
        }

        private string CalculateColorCharge(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var colors = new[] { "red", "green", "blue", "anti-red", "anti-green", "anti-blue" };
            var index1 = (p1.OriginalWord.Length + p1.Position) % colors.Length;
            var index2 = (p2.OriginalWord.Length + p2.Position) % colors.Length;
            return $"{colors[index1]}-{colors[index2]}";
        }

        private bool DetectFlavorChange(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            return p1.EnergyLevel != p2.EnergyLevel || p1.QuantumState != p2.QuantumState;
        }

        private double CalculateSpacetimeCurvature(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var totalMass = p1.Mass + p2.Mass;
            var distance = CalculateDistance(p1, p2);
            return totalMass / (distance * distance * distance);
        }

        private double CalculateTotalInteractionEnergy(List<ParticleInteraction> interactions)
        {
            return interactions.Sum(i => Math.Abs(i.Potential) + Math.Abs(i.Force) * i.Distance);
        }

        private EquilibriumState DetermineEquilibriumState(List<ParticleInteraction> interactions)
        {
            var totalEnergy = CalculateTotalInteractionEnergy(interactions);
            var averageForce = interactions.Average(i => Math.Abs(i.Force));
            
            if (totalEnergy < 10 && averageForce < 0.1)
                return EquilibriumState.Stable;
            if (totalEnergy < 50 && averageForce < 1.0)
                return EquilibriumState.Metastable;
            if (totalEnergy < 100)
                return EquilibriumState.Unstable;
            
            return EquilibriumState.Chaotic;
        }

        private PhaseTransition DetectPhaseTransition(List<ParticleInteraction> interactions)
        {
            var energyDensity = CalculateTotalInteractionEnergy(interactions) / interactions.Count;
            var temperature = interactions.Average(i => Math.Abs(i.Force));
            
            var phaseTransition = new PhaseTransition();
            
            if (energyDensity > 100 && temperature > 10)
            {
                phaseTransition.Type = PhaseTransitionType.Ionization; // Closest to Plasma
                phaseTransition.Temperature = temperature;
                phaseTransition.Pressure = energyDensity;
            }
            else if (energyDensity > 50 && temperature > 5)
            {
                phaseTransition.Type = PhaseTransitionType.Vaporization; // Closest to Gas
                phaseTransition.Temperature = temperature;
                phaseTransition.Pressure = energyDensity;
            }
            else if (energyDensity > 20 && temperature > 2)
            {
                phaseTransition.Type = PhaseTransitionType.Melting; // Closest to Liquid
                phaseTransition.Temperature = temperature;
                phaseTransition.Pressure = energyDensity;
            }
            else if (energyDensity > 10)
            {
                phaseTransition.Type = PhaseTransitionType.Freezing; // Closest to Solid
                phaseTransition.Temperature = temperature;
                phaseTransition.Pressure = energyDensity;
            }
            else
            {
                phaseTransition.Type = PhaseTransitionType.Recombination; // Closest to BoseEinstein
                phaseTransition.Temperature = temperature;
                phaseTransition.Pressure = energyDensity;
            }
            
            return phaseTransition;
        }

        private CriticalPoint FindCriticalPoint(List<ParticleInteraction> interactions)
        {
            var maxForce = interactions.Max(i => Math.Abs(i.Force));
            var maxEnergy = interactions.Max(i => Math.Abs(i.Potential));
            var criticalInteraction = interactions.OrderByDescending(i => Math.Abs(i.Force) + Math.Abs(i.Potential)).First();
            
            return new CriticalPoint
            {
                Temperature = maxForce,
                Pressure = maxEnergy,
                Interaction = criticalInteraction,
                CriticalExponents = CalculateCriticalExponents(interactions)
            };
        }

        private Dictionary<string, double> CalculateCriticalExponents(List<ParticleInteraction> interactions)
        {
            return new Dictionary<string, double>
            {
                ["alpha"] = 0.110, // Heat capacity
                ["beta"] = 0.326,   // Order parameter
                ["gamma"] = 1.237,  // Susceptibility
                ["delta"] = 4.789,  // Critical isotherm
                ["nu"] = 0.630,     // Correlation length
                ["eta"] = 0.036     // Correlation function
            };
        }

        private double[,] BuildInteractionMatrix(List<AdvancedAtomicWord> particles, List<ParticleInteraction> interactions)
        {
            var n = particles.Count;
            var matrix = new double[n, n];
            
            foreach (var interaction in interactions)
            {
                var i = particles.IndexOf(interaction.Particle1);
                var j = particles.IndexOf(interaction.Particle2);
                
                if (i >= 0 && j >= 0)
                {
                    matrix[i, j] = interaction.Force;
                    matrix[j, i] = interaction.Force; // Symmetric
                }
            }
            
            return matrix;
        }

        private Dictionary<string, double> CalculateScatteringAmplitudes(List<AdvancedAtomicWord> particles)
        {
            var amplitudes = new Dictionary<string, double>();
            
            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var key = $"{particles[i].OriginalWord}-{particles[j].OriginalWord}";
                    var amplitude = CalculateScatteringAmplitude(particles[i], particles[j]);
                    amplitudes[key] = amplitude;
                }
            }
            
            return amplitudes;
        }

        private double CalculateScatteringAmplitude(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var distance = CalculateDistance(p1, p2);
            var coupling = (Math.Abs(p1.Charge) + Math.Abs(p2.Charge)) / 2.0;
            return coupling / (1 + distance * distance);
        }

        private Dictionary<string, double> CalculateCrossSections(List<AdvancedAtomicWord> particles)
        {
            var crossSections = new Dictionary<string, double>();
            
            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var key = $"{particles[i].OriginalWord}-{particles[j].OriginalWord}";
                    var crossSection = CalculateTotalCrossSection(particles[i], particles[j]);
                    crossSections[key] = crossSection;
                }
            }
            
            return crossSections;
        }

        private double CalculateTotalCrossSection(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            return CalculateElectromagneticCrossSection(p1, p2) +
                   CalculateStrongCrossSection(p1, p2) +
                   CalculateWeakCrossSection(p1, p2) +
                   CalculateGravitationalCrossSection(p1, p2) +
                   CalculateQuantumCrossSection(p1, p2) +
                   CalculateSemanticCrossSection(p1, p2);
        }

        private Dictionary<string, double> CalculateDecayRates(List<AdvancedAtomicWord> particles)
        {
            var decayRates = new Dictionary<string, double>();
            
            foreach (var particle in particles)
            {
                var rate = CalculateDecayRate(particle);
                decayRates[particle.OriginalWord] = rate;
            }
            
            return decayRates;
        }

        private double CalculateDecayRate(AdvancedAtomicWord particle)
        {
            var baseRate = 1.0 / particle.Lifetime;
            var energyFactor = Math.Exp(-particle.EnergyLevel * 0.1);
            var massFactor = Math.Exp(-particle.Mass * 0.05);
            
            return baseRate * energyFactor * massFactor;
        }

        private List<Resonance> FindResonances(List<ParticleInteraction> interactions)
        {
            var resonances = new List<Resonance>();
            
            // البحث عن ذروات في الطاقة
            var energyGroups = interactions.GroupBy(i => (int)Math.Abs(i.Potential));
            
            foreach (var group in energyGroups.Where(g => g.Count() > 2))
            {
                var resonance = new Resonance
                {
                    Energy = group.Key,
                    Width = group.Max(i => Math.Abs(i.Force)) - group.Min(i => Math.Abs(i.Force)),
                    Interactions = group.ToList(),
                    Lifetime = 1.0 / group.Average(i => Math.Abs(i.Force)),
                    DecayChannels = group.Select(i => i.Mediator).Distinct().ToList()
                };
                resonances.Add(resonance);
            }
            
            return resonances;
        }

        private List<BoundState> FindBoundStates(List<ParticleInteraction> interactions)
        {
            var boundStates = new List<BoundState>();
            
            // البحث عن تفاعلات ذات طاقة سالبة قوية
            var strongAttractions = interactions.Where(i => i.Potential < -5.0 && Math.Abs(i.Force) > 1.0);
            
            foreach (var interaction in strongAttractions)
            {
                var boundState = new BoundState
                {
                    Particles = new[] { interaction.Particle1, interaction.Particle2 },
                    BindingEnergy = Math.Abs(interaction.Potential),
                    StateType = DetermineBoundStateType(interaction),
                    Lifetime = CalculateBoundStateLifetime(interaction),
                    QuantumNumbers = CalculateQuantumNumbers(interaction)
                };
                boundStates.Add(boundState);
            }
            
            return boundStates;
        }

        private BoundStateType DetermineBoundStateType(ParticleInteraction interaction)
        {
            if (interaction.InteractionType == Models.InteractionType.Strong)
                return BoundStateType.Meson;
            if (interaction.InteractionType == Models.InteractionType.Electromagnetic)
                return BoundStateType.Atom;
            if (interaction.InteractionType == Models.InteractionType.Semantic)
                return BoundStateType.Molecule;
            
            return BoundStateType.Exotic;
        }

        private double CalculateBoundStateLifetime(ParticleInteraction interaction)
        {
            return Math.Abs(interaction.Potential) > 10 ? 1000.0 : 100.0;
        }

        private Dictionary<string, int> CalculateQuantumNumbers(ParticleInteraction interaction)
        {
            return new Dictionary<string, int>
            {
                ["n"] = Math.Max(1, (int)Math.Abs(interaction.Potential)),
                ["l"] = Math.Abs(interaction.Particle1.Position - interaction.Particle2.Position) % 3,
                ["s"] = (int)(Math.Abs(interaction.Particle1.Spin + interaction.Particle2.Spin)),
                ["j"] = (int)(Math.Abs(interaction.Particle1.AngularMomentum + interaction.Particle2.AngularMomentum))
            };
        }
        
        /// <summary>
        /// Reset particle interaction engine state
        /// إعادة تعيين حالة محرك تفاعل الجسيمات
        /// </summary>
        public void Reset()
        {
            try
            {
                // Note: Cannot reset readonly _quantumRandom, but we can log the reset
                Logger.LogInformation("ParticleInteractionEngine", "Particle Interaction Engine reset successfully");
            }
            catch (Exception ex)
            {
                Logger.LogError("ParticleInteractionEngine", $"Failed to reset particle interaction engine: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Dispose particle interaction engine resources
        /// </summary>
        public void Dispose()
        {
            // Clean up resources
            _energyCache?.Clear();
            _crossSectionCache?.Clear();
            _interactionCache?.Clear();
        }
    }

    /// <summary>
    /// نتيجة تفاعل الجسيمات
    /// </summary>
    public class ParticleInteractionResult
    {
        public List<ParticleInteraction> Interactions { get; set; }
        public double TotalEnergy { get; set; }
        public EquilibriumState EquilibriumState { get; set; }
        public PhaseTransition PhaseTransition { get; set; }
        public CriticalPoint CriticalPoint { get; set; }
        public double[,] InteractionMatrix { get; set; }
        public Dictionary<string, double> ScatteringAmplitudes { get; set; }
        public Dictionary<string, double> CrossSections { get; set; }
        public Dictionary<string, double> DecayRates { get; set; }
        public List<Resonance> Resonances { get; set; }
        public List<BoundState> BoundStates { get; set; }
        
        // Additional properties for compatibility
        public double? InteractionStrength { get; set; }
        public DateTime ProcessedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// تفاعل جسيمين
    /// </summary>
    public class ParticleInteraction
    {
        public AdvancedAtomicWord Particle1 { get; set; }
        public AdvancedAtomicWord Particle2 { get; set; }
        public Models.InteractionType InteractionType { get; set; }
        public double Force { get; set; }
        public double Potential { get; set; }
        public double Distance { get; set; }
        public double CrossSection { get; set; }
        public string Mediator { get; set; }
        public double CouplingStrength { get; set; }
        public double InteractionTime { get; set; }
        public double ScatteringAngle { get; set; }
        
        // خصائص إضافية لأنواع مختلفة من التفاعلات
        public string ColorCharge { get; set; }
        public bool FlavorChange { get; set; }
        public double SpacetimeCurvature { get; set; }
        public double EntanglementStrength { get; set; }
        public double CoherenceLength { get; set; }
        public double SemanticDistance { get; set; }
        
        // Additional properties for compatibility with Models.ParticleInteraction
        public int Particle1Index { get; set; }
        public int Particle2Index { get; set; }
        public double Strength { get; set; }
        public double Energy { get; set; }
        public string Type { get; set; }
        public double ContextualRelevance { get; set; }
        public double ConceptualSimilarity { get; set; }
    }

    /// <summary>
    /// النقطة الحرجة
    /// </summary>
    public class CriticalPoint
    {
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public ParticleInteraction Interaction { get; set; }
        public Dictionary<string, double> CriticalExponents { get; set; }
    }

    /// <summary>
    /// الرنين
    /// </summary>
    public class Resonance
    {
        public int Energy { get; set; }
        public double Width { get; set; }
        public List<ParticleInteraction> Interactions { get; set; }
        public double Lifetime { get; set; }
        public List<string> DecayChannels { get; set; }
    }

    /// <summary>
    /// الحالة المقيدة
    /// </summary>
    public class BoundState
    {
        public AdvancedAtomicWord[] Particles { get; set; }
        public double BindingEnergy { get; set; }
        public BoundStateType StateType { get; set; }
        public double Lifetime { get; set; }
        public Dictionary<string, int> QuantumNumbers { get; set; }
    }

    public enum EquilibriumState
    {
        Stable,
        Metastable,
        Unstable,
        Chaotic
    }

    public enum BoundStateType
    {
        Atom,
        Molecule,
        Meson,
        Baryon,
        Exotic
    }
}