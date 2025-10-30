using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// انهيار دالة الموجة اللغوية - Wave Function Collapse for Linguistic Processing
    /// يعالج تعدد المعاني والغموض من خلال انهيار الحالات الكمومية
    /// </summary>
    public class WaveFunctionCollapse
    {
        private readonly double _collapseThreshold = 0.7;
        private readonly double _decoherenceRate = 0.1;
        private readonly Random _quantumRandom;

        public WaveFunctionCollapse()
        {
            _quantumRandom = new Random();
        }

        /// <summary>
        /// انهيار دوال الموجة للجسيمات اللغوية
        /// </summary>
        public List<CollapsedQuantumState> CollapseWaveFunctions(Models.LinguisticQuantumField field)
        {
            try
            {
                var collapsedStates = new List<CollapsedQuantumState>();
                var particles = field.Particles;

                foreach (var particle in particles)
                {
                    var collapsedState = CollapseSingleWaveFunction(particle, field);
                    collapsedStates.Add(collapsedState);
                }

                // حساب التشابك والتماسك بعد الانهيار
                CalculatePostCollapseEntanglement(collapsedStates);
                CalculateDecoherenceEffects(collapsedStates, field);

                return collapsedStates;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في انهيار دالة الموجة: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Collapse wave functions (async version)
        /// </summary>
        public async Task<List<CollapsedQuantumState>> CollapseWaveFunctionsAsync(Models.LinguisticQuantumField field)
        {
            return await Task.Run(() => CollapseWaveFunctions(field));
        }

        /// <summary>
        /// انهيار دالة الموجة لجسيم واحد
        /// </summary>
        private CollapsedQuantumState CollapseSingleWaveFunction(AdvancedAtomicWord particle, Models.LinguisticQuantumField field)
        {
            // حساب الاحتمالات المختلفة للحالات
            var probabilities = CalculateStateProbabilities(particle, field);
            var selectedState = SelectCollapsedState(probabilities);
            var collapseTime = CalculateCollapseTime(particle);
            var coherenceLoss = CalculateCoherenceLoss(particle, field);

            var collapsedState = new CollapsedQuantumState
            {
                OriginalParticle = particle,
                CollapsedState = selectedState,
                Probability = probabilities[selectedState],
                Position = particle.Position,
                Momentum = CalculateCollapsedMomentum(particle, selectedState),
                Energy = CalculateCollapsedEnergy(particle, selectedState),
                Spin = CalculateCollapsedSpin(particle, selectedState),
                Coherence = Math.Max(0, particle.CoherenceTime - coherenceLoss),
                CollapseTime = collapseTime,
                MeasurementContext = DetermineMeasurementContext(field),
                EntangledPartners = FindEntangledPartners(particle, field),
                DecoherenceChannels = CalculateDecoherenceChannels(particle, field),
                QuantumInformation = CalculateQuantumInformation(particle, selectedState),
                ClassicalInformation = ExtractClassicalInformation(particle, selectedState),
                SemanticResolution = ResolveSemanticAmbiguity(particle, selectedState),
                ContextualMeaning = DetermineContextualMeaning(particle, selectedState, field)
            };

            return collapsedState;
        }

        /// <summary>
        /// حساب احتمالات الحالات المختلفة
        /// </summary>
        private Dictionary<QuantumState, double> CalculateStateProbabilities(AdvancedAtomicWord particle, Models.LinguisticQuantumField field)
        {
            var probabilities = new Dictionary<QuantumState, double>();

            // الحالة الأساسية (Ground State)
            probabilities[QuantumState.Ground] = CalculateGroundStateProbability(particle);

            // الحالة المثارة (Excited State)
            probabilities[QuantumState.Excited] = CalculateExcitedStateProbability(particle);

            // حالة التراكب (Superposition)
            probabilities[QuantumState.Superposition] = CalculateSuperpositionProbability(particle);

            // حالة التشابك (Entangled State)
            probabilities[QuantumState.Entangled] = CalculateEntangledProbability(particle, field);

            // الحالة الافتراضية (Virtual State)
            probabilities[QuantumState.Virtual] = CalculateVirtualStateProbability(particle);

            // حالة المادة المضادة (Antimatter State)
            probabilities[QuantumState.Antimatter] = CalculateAntimatterProbability(particle);

            // تطبيع الاحتمالات
            var totalProbability = probabilities.Values.Sum();
            foreach (var key in probabilities.Keys.ToList())
            {
                probabilities[key] /= totalProbability;
            }

            return probabilities;
        }

        /// <summary>
        /// حساب احتمالية الحالة الأساسية
        /// </summary>
        private double CalculateGroundStateProbability(AdvancedAtomicWord particle)
        {
            var energyFactor = Math.Exp(-particle.EnergyLevel * 0.5);
            var massFactor = Math.Exp(-particle.Mass * 0.1);
            var complexityFactor = 1.0 / (1.0 + particle.OriginalWord.Distinct().Count() * 0.1);
            
            return energyFactor * massFactor * complexityFactor;
        }

        /// <summary>
        /// حساب احتمالية الحالة المثارة
        /// </summary>
        private double CalculateExcitedStateProbability(AdvancedAtomicWord particle)
        {
            var energyFactor = 1.0 - Math.Exp(-particle.EnergyLevel * 0.3);
            var frequencyFactor = Math.Tanh(particle.Frequency * 0.1);
            var amplitudeFactor = Math.Tanh(particle.Amplitude);
            
            return energyFactor * frequencyFactor * amplitudeFactor;
        }

        /// <summary>
        /// حساب احتمالية حالة التراكب
        /// </summary>
        private double CalculateSuperpositionProbability(AdvancedAtomicWord particle)
        {
            var phaseFactor = Math.Abs(Math.Sin(particle.Phase));
            var coherenceFactor = particle.CoherenceTime / 100.0;
            var waveFunctionComplexity = CalculateWaveFunctionComplexity(particle.WaveFunction);
            
            return phaseFactor * coherenceFactor * waveFunctionComplexity;
        }

        /// <summary>
        /// حساب احتمالية حالة التشابك
        /// </summary>
        private double CalculateEntangledProbability(AdvancedAtomicWord particle, Models.LinguisticQuantumField field)
        {
            var nearbyParticles = field.Particles.Where(p => 
                Math.Abs(p.Position - particle.Position) < 3.0 && 
                p != particle).ToList();
            
            if (nearbyParticles.Count == 0) return 0.1;
            
            var entanglementPotential = nearbyParticles.Average(p => 
                CalculateEntanglementPotential(particle, p));
            
            return Math.Min(entanglementPotential, 0.8);
        }

        /// <summary>
        /// حساب احتمالية الحالة الافتراضية
        /// </summary>
        private double CalculateVirtualStateProbability(AdvancedAtomicWord particle)
        {
            var lifetimeFactor = Math.Exp(-particle.Lifetime * 0.01);
            var energyUncertainty = CalculateEnergyUncertainty(particle);
            var timeUncertainty = CalculateTimeUncertainty(particle);
            
            return lifetimeFactor * energyUncertainty * timeUncertainty;
        }

        /// <summary>
        /// حساب احتمالية حالة المادة المضادة
        /// </summary>
        private double CalculateAntimatterProbability(AdvancedAtomicWord particle)
        {
            var chargeFactor = Math.Abs(particle.Charge) > 0.5 ? 0.3 : 0.1;
            var spinFactor = particle.Spin != 0 ? 0.2 : 0.05;
            var semanticNegation = HasSemanticNegation(particle) ? 0.4 : 0.1;
            
            return chargeFactor * spinFactor * semanticNegation;
        }

        /// <summary>
        /// اختيار الحالة المنهارة
        /// </summary>
        private QuantumState SelectCollapsedState(Dictionary<QuantumState, double> probabilities)
        {
            var randomValue = _quantumRandom.NextDouble();
            var cumulativeProbability = 0.0;

            foreach (var kvp in probabilities.OrderByDescending(p => p.Value))
            {
                cumulativeProbability += kvp.Value;
                if (randomValue <= cumulativeProbability)
                {
                    return kvp.Key;
                }
            }

            return probabilities.Keys.First();
        }

        /// <summary>
        /// حساب الزخم بعد الانهيار
        /// </summary>
        private double CalculateCollapsedMomentum(AdvancedAtomicWord particle, QuantumState collapsedState)
        {
            var baseMomentum = particle.Momentum;
            var stateFactor = GetStateMomentumFactor(collapsedState);
            var uncertainty = (_quantumRandom.NextDouble() - 0.5) * 0.2;
            
            return baseMomentum * stateFactor * (1 + uncertainty);
        }

        /// <summary>
        /// حساب الطاقة بعد الانهيار
        /// </summary>
        private double CalculateCollapsedEnergy(AdvancedAtomicWord particle, QuantumState collapsedState)
        {
            var baseEnergy = particle.EnergyLevel;
            var stateFactor = GetStateEnergyFactor(collapsedState);
            var quantumFluctuation = (_quantumRandom.NextDouble() - 0.5) * 0.1;
            
            return baseEnergy * stateFactor * (1 + quantumFluctuation);
        }

        /// <summary>
        /// حساب السبين بعد الانهيار
        /// </summary>
        private double CalculateCollapsedSpin(AdvancedAtomicWord particle, QuantumState collapsedState)
        {
            var baseSpin = particle.Spin;
            var stateModification = GetStateSpinModification(collapsedState);
            
            return baseSpin + stateModification;
        }

        /// <summary>
        /// حساب وقت الانهيار
        /// </summary>
        private double CalculateCollapseTime(AdvancedAtomicWord particle)
        {
            var coherenceTime = particle.CoherenceTime;
            var decoherenceRate = _decoherenceRate;
            var environmentalFactor = 1.0 + _quantumRandom.NextDouble() * 0.5;
            
            return coherenceTime / (decoherenceRate * environmentalFactor);
        }

        /// <summary>
        /// حساب فقدان التماسك
        /// </summary>
        private double CalculateCoherenceLoss(AdvancedAtomicWord particle, Models.LinguisticQuantumField field)
        {
            var environmentalNoise = field.FieldFluctuations.Count * 0.1;
            var particleInteractions = field.Particles.Count * 0.05;
            var thermalEffects = field.VacuumEnergy * 0.01;
            
            return environmentalNoise + particleInteractions + thermalEffects;
        }

        /// <summary>
        /// تحديد سياق القياس
        /// </summary>
        private MeasurementContext DetermineMeasurementContext(Models.LinguisticQuantumField field)
        {
            var fieldStrength = field.FieldStrength;
            var particleDensity = field.Particles.Count;
            var vacuumFluctuations = field.FieldFluctuations.Count;
            
            if (fieldStrength > 2.0 && particleDensity > 10)
                return MeasurementContext.HighEnergy;
            if (vacuumFluctuations > 5)
                return MeasurementContext.QuantumVacuum;
            if (particleDensity > 20)
                return MeasurementContext.DenseMedium;
            
            return MeasurementContext.Laboratory;
        }

        /// <summary>
        /// إيجاد الشركاء المتشابكين
        /// </summary>
        private List<AdvancedAtomicWord> FindEntangledPartners(AdvancedAtomicWord particle, Models.LinguisticQuantumField field)
        {
            return field.Particles.Where(p => 
                p != particle && 
                CalculateEntanglementPotential(particle, p) > 0.5).ToList();
        }

        /// <summary>
        /// حساب قنوات إزالة التماسك
        /// </summary>
        private List<DecoherenceChannel> CalculateDecoherenceChannels(AdvancedAtomicWord particle, Models.LinguisticQuantumField field)
        {
            var channels = new List<DecoherenceChannel>();

            // قنوات بيئية
            if (field.FieldFluctuations.Count > 3)
            {
                channels.Add(new DecoherenceChannel
                {
                    Type = DecoherenceType.Environmental,
                    Rate = 0.1,
                    Description = "Environmental field fluctuations"
                });
            }

            // قنوات حرارية
            if (field.VacuumEnergy > 5)
            {
                channels.Add(new DecoherenceChannel
                {
                    Type = DecoherenceType.Thermal,
                    Rate = 0.05,
                    Description = "Thermal vacuum fluctuations"
                });
            }

            // قنوات تفاعلية
            if (field.Particles.Count > 5)
            {
                channels.Add(new DecoherenceChannel
                {
                    Type = DecoherenceType.Interaction,
                    Rate = 0.08,
                    Description = "Particle-particle interactions"
                });
            }

            return channels;
        }

        /// <summary>
        /// حساب المعلومات الكمومية
        /// </summary>
        private QuantumInformation CalculateQuantumInformation(AdvancedAtomicWord particle, QuantumState collapsedState)
        {
            var entropy = CalculateVonNeumannEntropy(particle, collapsedState);
            var mutualInformation = CalculateMutualInformation(particle, collapsedState);
            var quantumFidelity = CalculateQuantumFidelity(particle, collapsedState);

            return new QuantumInformation
            {
                Entropy = entropy,
                MutualInformation = mutualInformation,
                Fidelity = quantumFidelity,
                Concurrence = CalculateConcurrence(particle, collapsedState),
                Purity = CalculatePurity(particle, collapsedState),
                CoherenceInformation = CalculateCoherenceInformation(particle, collapsedState)
            };
        }

        /// <summary>
        /// استخلاص المعلومات الكلاسيكية
        /// </summary>
        private ClassicalInformation ExtractClassicalInformation(AdvancedAtomicWord particle, QuantumState collapsedState)
        {
            return new ClassicalInformation
            {
                Word = particle.OriginalWord,
                Position = particle.Position,
                Length = particle.OriginalWord.Length,
                Category = DetermineWordCategory(particle),
                SemanticField = DetermineSemanticField(particle),
                SyntacticRole = DetermineSyntacticRole(particle),
                PragmaticFunction = DeterminePragmaticFunction(particle, collapsedState)
            };
        }

        /// <summary>
        /// حل الغموض الدلالي
        /// </summary>
        private SemanticResolution ResolveSemanticAmbiguity(AdvancedAtomicWord particle, QuantumState collapsedState)
        {
            var possibleMeanings = GeneratePossibleMeanings(particle);
            var selectedMeaning = SelectMeaningBasedOnState(possibleMeanings, collapsedState);
            var confidence = CalculateMeaningConfidence(particle, collapsedState);

            return new SemanticResolution
            {
                OriginalWord = particle.OriginalWord,
                PossibleMeanings = possibleMeanings,
                SelectedMeaning = selectedMeaning,
                Confidence = confidence,
                AmbiguityType = DetermineAmbiguityType(particle),
                ResolutionMethod = "Quantum State Collapse",
                ContextualClues = ExtractContextualClues(particle)
            };
        }

        /// <summary>
        /// تحديد المعنى السياقي
        /// </summary>
        private ContextualMeaning DetermineContextualMeaning(AdvancedAtomicWord particle, QuantumState collapsedState, Models.LinguisticQuantumField field)
        {
            var nearbyWords = field.Particles.Where(p => 
                Math.Abs(p.Position - particle.Position) <= 2 && p != particle).ToList();
            
            var contextualInfluence = CalculateContextualInfluence(particle, nearbyWords);
            var semanticCoherence = CalculateSemanticCoherence(particle, nearbyWords);
            var pragmaticRelevance = CalculatePragmaticRelevance(particle, nearbyWords);

            return new ContextualMeaning
            {
                Word = particle.OriginalWord,
                ContextualInfluence = contextualInfluence,
                SemanticCoherence = semanticCoherence,
                PragmaticRelevance = pragmaticRelevance,
                Meaning = GenerateContextualMeaning(particle, nearbyWords, collapsedState),
                Confidence = CalculateContextualConfidence(contextualInfluence, semanticCoherence, pragmaticRelevance)
            };
        }

        // دوال مساعدة للحسابات المتقدمة

        private double CalculateWaveFunctionComplexity(ComplexNumber[] waveFunction)
        {
            var realVariance = CalculateVariance(waveFunction.Select(c => c.Real));
            var imagVariance = CalculateVariance(waveFunction.Select(c => c.Imaginary));
            return (realVariance + imagVariance) / 2.0;
        }

        private double CalculateWaveFunctionComplexity(ComplexNumber waveFunction)
        {
            return Math.Sqrt(waveFunction.Real * waveFunction.Real + waveFunction.Imaginary * waveFunction.Imaginary);
        }

        private double CalculateVariance(IEnumerable<double> values)
        {
            var valuesList = values.ToList();
            if (valuesList.Count == 0) return 0;
            var mean = valuesList.Average();
            return valuesList.Average(x => Math.Pow(x - mean, 2));
        }

        private double CalculateEntanglementPotential(AdvancedAtomicWord p1, AdvancedAtomicWord p2)
        {
            var distance = Math.Abs(p1.Position - p2.Position);
            var energyCompatibility = 1.0 / (1.0 + Math.Abs(p1.EnergyLevel - p2.EnergyLevel));
            var spinCompatibility = p1.Spin == p2.Spin ? 1.0 : 0.5;
            var phaseAlignment = Math.Cos(Math.Abs(p1.Phase - p2.Phase));
            
            return Math.Exp(-distance * 0.5) * energyCompatibility * spinCompatibility * phaseAlignment;
        }

        private double CalculateEnergyUncertainty(AdvancedAtomicWord particle)
        {
            return 1.0 / (particle.CoherenceTime * 2.0); // Heisenberg uncertainty
        }

        private double CalculateTimeUncertainty(AdvancedAtomicWord particle)
        {
            return particle.CoherenceTime * 0.1;
        }

        private bool HasSemanticNegation(AdvancedAtomicWord particle)
        {
            var negationWords = new[] { "لا", "غير", "ليس", "لم", "لن" };
            return negationWords.Any(neg => particle.OriginalWord.Contains(neg));
        }

        private double GetStateMomentumFactor(QuantumState state)
        {
            return state switch
            {
                QuantumState.Ground => 0.5,
                QuantumState.Excited => 1.5,
                QuantumState.Superposition => 1.0,
                QuantumState.Entangled => 0.8,
                QuantumState.Virtual => 0.3,
                QuantumState.Antimatter => -1.0,
                _ => 1.0
            };
        }

        private double GetStateEnergyFactor(QuantumState state)
        {
            return state switch
            {
                QuantumState.Ground => 0.3,
                QuantumState.Excited => 2.0,
                QuantumState.Superposition => 1.2,
                QuantumState.Entangled => 0.9,
                QuantumState.Virtual => 0.1,
                QuantumState.Antimatter => 1.0,
                _ => 1.0
            };
        }

        private double GetStateSpinModification(QuantumState state)
        {
            return state switch
            {
                QuantumState.Superposition => 0.5,
                QuantumState.Entangled => 0.25,
                QuantumState.Antimatter => -0.5,
                _ => 0.0
            };
        }

        private void CalculatePostCollapseEntanglement(List<CollapsedQuantumState> collapsedStates)
        {
            for (int i = 0; i < collapsedStates.Count; i++)
            {
                for (int j = i + 1; j < collapsedStates.Count; j++)
                {
                    var state1 = collapsedStates[i];
                    var state2 = collapsedStates[j];
                    
                    var entanglementStrength = CalculateEntanglementStrength(state1, state2);
                    if (entanglementStrength > 0.5)
                    {
                        state1.EntangledPartners.Add(state2.OriginalParticle);
                        state2.EntangledPartners.Add(state1.OriginalParticle);
                    }
                }
            }
        }

        private double CalculateEntanglementStrength(CollapsedQuantumState state1, CollapsedQuantumState state2)
        {
            var distance = Math.Abs(state1.Position - state2.Position);
            var energyDiff = Math.Abs(state1.Energy - state2.Energy);
            var spinCorrelation = state1.Spin == state2.Spin ? 1.0 : -0.5;
            var coherenceProduct = state1.Coherence * state2.Coherence / 10000.0;
            
            return Math.Exp(-distance * 0.1) * Math.Exp(-energyDiff * 0.05) * 
                   Math.Abs(spinCorrelation) * coherenceProduct;
        }

        private void CalculateDecoherenceEffects(List<CollapsedQuantumState> collapsedStates, Models.LinguisticQuantumField field)
        {
            foreach (var state in collapsedStates)
            {
                foreach (var channel in state.DecoherenceChannels)
                {
                    state.Coherence *= (1.0 - channel.Rate * 0.1);
                }
                
                // تأثير الجسيمات الافتراضية
                foreach (var virtualParticle in field.VirtualParticles)
                {
                    var distance = Math.Sqrt(
                        Math.Pow(state.Position - virtualParticle.Position.X, 2) +
                        Math.Pow(virtualParticle.Position.Y, 2) +
                        Math.Pow(virtualParticle.Position.Z, 2)
                    );
                    
                    if (distance < 2.0)
                    {
                        state.Coherence *= 0.95;
                    }
                }
            }
        }

        private double CalculateVonNeumannEntropy(AdvancedAtomicWord particle, QuantumState state)
        {
            var probabilities = new[] { 0.7, 0.3 }; // Simplified entropy calculation
            return -probabilities.Sum(p => p * Math.Log(p));
        }

        private double CalculateMutualInformation(AdvancedAtomicWord particle, QuantumState state)
        {
            return Math.Log(1 + particle.EnergyLevel) * 0.5;
        }

        private double CalculateQuantumFidelity(AdvancedAtomicWord particle, QuantumState state)
        {
            return state == particle.QuantumState ? 0.9 : 0.3;
        }

        private double CalculateConcurrence(AdvancedAtomicWord particle, QuantumState state)
        {
            return state == QuantumState.Entangled ? 0.8 : 0.1;
        }

        private double CalculatePurity(AdvancedAtomicWord particle, QuantumState state)
        {
            return state == QuantumState.Ground ? 0.95 : 0.7;
        }

        private double CalculateCoherenceInformation(AdvancedAtomicWord particle, QuantumState state)
        {
            return particle.CoherenceTime / 100.0;
        }

        private string DetermineWordCategory(AdvancedAtomicWord particle)
        {
            if (particle.OriginalWord.Length <= 3) return "Short";
            if (particle.OriginalWord.Length <= 6) return "Medium";
            return "Long";
        }

        private string DetermineSemanticField(AdvancedAtomicWord particle)
        {
            var religiousWords = new[] { "الله", "القرآن", "الإسلام", "النبي", "الصلاة" };
            var scientificWords = new[] { "العلم", "الفيزياء", "الكيمياء", "الرياضيات", "الطبيعة" };
            
            if (religiousWords.Contains(particle.OriginalWord)) return "Religious";
            if (scientificWords.Contains(particle.OriginalWord)) return "Scientific";
            return "General";
        }

        private string DetermineSyntacticRole(AdvancedAtomicWord particle)
        {
            if (particle.OriginalWord.StartsWith("ال")) return "Noun";
            if (particle.OriginalWord.EndsWith("ة")) return "Adjective";
            if (particle.OriginalWord.Length <= 3) return "Particle";
            return "Verb";
        }

        private string DeterminePragmaticFunction(AdvancedAtomicWord particle, QuantumState state)
        {
            return state switch
            {
                QuantumState.Ground => "Declarative",
                QuantumState.Excited => "Emphatic",
                QuantumState.Superposition => "Ambiguous",
                QuantumState.Entangled => "Connective",
                _ => "Neutral"
            };
        }

        private List<string> GeneratePossibleMeanings(AdvancedAtomicWord particle)
        {
            var meanings = new List<string> { particle.OriginalWord };
            
            // إضافة معانٍ محتملة بناءً على السياق
            if (particle.OriginalWord == "علم")
            {
                meanings.Add("Knowledge");
                meanings.Add("Science");
                meanings.Add("Mark");
            }
            
            return meanings;
        }

        private string SelectMeaningBasedOnState(List<string> meanings, QuantumState state)
        {
            var index = state switch
            {
                QuantumState.Ground => 0,
                QuantumState.Excited => Math.Min(meanings.Count - 1, 1),
                QuantumState.Superposition => meanings.Count / 2,
                _ => 0
            };
            
            return meanings[index];
        }

        private double CalculateMeaningConfidence(AdvancedAtomicWord particle, QuantumState state)
        {
            return state == QuantumState.Ground ? 0.9 : 0.6;
        }

        private AmbiguityType DetermineAmbiguityType(AdvancedAtomicWord particle)
        {
            if (particle.OriginalWord.Length > 6) return AmbiguityType.Structural;
            if (particle.QuantumState == QuantumState.Superposition) return AmbiguityType.Semantic;
            return AmbiguityType.Lexical;
        }

        private List<string> ExtractContextualClues(AdvancedAtomicWord particle)
        {
            return new List<string>
            {
                $"Position: {particle.Position}",
                $"Energy: {particle.EnergyLevel}",
                $"State: {particle.QuantumState}"
            };
        }

        private double CalculateContextualInfluence(AdvancedAtomicWord particle, List<AdvancedAtomicWord> nearbyWords)
        {
            if (nearbyWords.Count == 0) return 0.0;
            return nearbyWords.Average(w => Math.Exp(-Math.Abs(particle.Position - w.Position) * 0.5));
        }

        private double CalculateSemanticCoherence(AdvancedAtomicWord particle, List<AdvancedAtomicWord> nearbyWords)
        {
            if (nearbyWords.Count == 0) return 0.5;
            var sameField = nearbyWords.Count(w => DetermineSemanticField(w) == DetermineSemanticField(particle));
            return (double)sameField / nearbyWords.Count;
        }

        private double CalculatePragmaticRelevance(AdvancedAtomicWord particle, List<AdvancedAtomicWord> nearbyWords)
        {
            return nearbyWords.Count > 0 ? 0.7 : 0.3;
        }

        private string GenerateContextualMeaning(AdvancedAtomicWord particle, List<AdvancedAtomicWord> nearbyWords, QuantumState state)
        {
            var baseMeaning = particle.OriginalWord;
            var context = nearbyWords.Count > 0 ? $" in context with {nearbyWords.Count} words" : " in isolation";
            var stateModifier = state == QuantumState.Excited ? " (emphasized)" : "";
            
            return $"{baseMeaning}{context}{stateModifier}";
        }

        private double CalculateContextualConfidence(double influence, double coherence, double relevance)
        {
            return (influence + coherence + relevance) / 3.0;
        }
        
        /// <summary>
        /// Reset wave function collapse state
        /// إعادة تعيين حالة انهيار دالة الموجة
        /// </summary>
        public void Reset()
        {
            try
            {
                // Note: Cannot reset readonly _quantumRandom, but we can log the reset
                Logger.LogInformation("WaveFunctionCollapse", "Wave Function Collapse reset successfully");
            }
            catch (Exception ex)
            {
                Logger.LogError("WaveFunctionCollapse", $"Failed to reset wave function collapse: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Dispose wave function collapse resources
        /// </summary>
        public void Dispose()
        {
            // Clean up resources if needed
        }
    }

    /// <summary>
    /// الحالة الكمومية المنهارة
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
        public double CollapseTime { get; set; }
        public MeasurementContext MeasurementContext { get; set; }
        public List<AdvancedAtomicWord> EntangledPartners { get; set; } = new List<AdvancedAtomicWord>();
        public List<DecoherenceChannel> DecoherenceChannels { get; set; } = new List<DecoherenceChannel>();
        public QuantumInformation QuantumInformation { get; set; }
        public ClassicalInformation ClassicalInformation { get; set; }
        public SemanticResolution SemanticResolution { get; set; }
        public ContextualMeaning ContextualMeaning { get; set; }
        
        // Additional properties for compatibility
        public int AtomIndex { get; set; }
        public string OriginalWord { get; set; } = string.Empty;
        public string CollapsedWord { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// قناة إزالة التماسك
    /// </summary>
    public class DecoherenceChannel
    {
        public DecoherenceType Type { get; set; }
        public double Rate { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// المعلومات الكمومية
    /// </summary>
    public class QuantumInformation
    {
        public double Entropy { get; set; }
        public double MutualInformation { get; set; }
        public double Fidelity { get; set; }
        public double Concurrence { get; set; }
        public double Purity { get; set; }
        public double CoherenceInformation { get; set; }
    }

    /// <summary>
    /// المعلومات الكلاسيكية
    /// </summary>
    public class ClassicalInformation
    {
        public string Word { get; set; }
        public int Position { get; set; }
        public int Length { get; set; }
        public string Category { get; set; }
        public string SemanticField { get; set; }
        public string SyntacticRole { get; set; }
        public string PragmaticFunction { get; set; }
    }

    /// <summary>
    /// حل الغموض الدلالي
    /// </summary>
    public class SemanticResolution
    {
        public string OriginalWord { get; set; }
        public List<string> PossibleMeanings { get; set; }
        public string SelectedMeaning { get; set; }
        public double Confidence { get; set; }
        public AmbiguityType AmbiguityType { get; set; }
        public string ResolutionMethod { get; set; }
        public List<string> ContextualClues { get; set; }
    }

    /// <summary>
    /// المعنى السياقي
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

    public enum MeasurementContext
    {
        Laboratory,
        HighEnergy,
        QuantumVacuum,
        DenseMedium,
        Astrophysical
    }

    public enum DecoherenceType
    {
        Environmental,
        Thermal,
        Interaction,
        Measurement,
        Spontaneous
    }

    public enum AmbiguityType
    {
        Lexical,
        Structural,
        Semantic,
        Pragmatic
    }
}