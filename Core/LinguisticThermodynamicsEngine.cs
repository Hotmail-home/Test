using System;
using System.Collections.Generic;
using System.Linq;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// محرك الديناميكا الحرارية اللغوية - Linguistic Thermodynamics Engine
    /// يعالج النصوص باستخدام مبادئ الديناميكا الحرارية والانتروبيا
    /// </summary>
    public class LinguisticThermodynamicsEngine
    {
        private readonly double _boltzmannConstant = 1.380649e-23;
        private readonly double _gasConstant = 8.314462618;
        private readonly double _linguisticTemperatureScale = 300.0; // Kelvin
        private readonly Random _thermoRandom;

        public LinguisticThermodynamicsEngine()
        {
            _thermoRandom = new Random();
        }

        /// <summary>
        /// معالجة النص باستخدام الديناميكا الحرارية اللغوية
        /// </summary>
        public ThermodynamicsResult ProcessTextWithThermodynamics(string text)
        {
            try
            {
                var linguisticSystem = CreateLinguisticSystem(text);
                var entropy = CalculateSystemEntropy(linguisticSystem);
                var enthalpy = CalculateSystemEnthalpy(linguisticSystem);
                var equilibrium = FindThermalEquilibrium(linguisticSystem);
                var heatFlow = CalculateHeatFlow(linguisticSystem);

                var result = new ThermodynamicsResult
                {
                    OriginalText = text,
                    LinguisticSystem = linguisticSystem,
                    SystemEntropy = entropy,
                    SystemEnthalpy = enthalpy,
                    ThermalEquilibrium = equilibrium,
                    HeatFlow = heatFlow,
                    TemperatureDistribution = CalculateTemperatureDistribution(linguisticSystem),
                    PressureDistribution = CalculatePressureDistribution(linguisticSystem),
                    VolumeDistribution = CalculateVolumeDistribution(linguisticSystem),
                    InternalEnergy = CalculateInternalEnergy(linguisticSystem),
                    GibbsFreeEnergy = CalculateGibbsFreeEnergy(linguisticSystem),
                    HelmholtzFreeEnergy = CalculateHelmholtzFreeEnergy(linguisticSystem),
                    ChemicalPotential = CalculateChemicalPotential(linguisticSystem),
                    PhaseTransitions = DetectPhaseTransitions(linguisticSystem),
                    ThermodynamicProcesses = IdentifyThermodynamicProcesses(linguisticSystem),
                    HeatCapacity = CalculateHeatCapacity(linguisticSystem),
                    Compressibility = CalculateCompressibility(linguisticSystem),
                    ThermalExpansion = CalculateThermalExpansion(linguisticSystem)
                };

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في المعالجة بالديناميكا الحرارية: {ex.Message}");
            }
        }

        /// <summary>
        /// إنشاء نظام لغوي حراري
        /// </summary>
        private LinguisticThermodynamicSystem CreateLinguisticSystem(string text)
        {
            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var particles = new List<LinguisticThermodynamicParticle>();

            for (int i = 0; i < words.Length; i++)
            {
                var particle = CreateThermodynamicParticle(words[i], i);
                particles.Add(particle);
            }

            var system = new LinguisticThermodynamicSystem
            {
                Particles = particles,
                SystemTemperature = CalculateSystemTemperature(particles),
                SystemPressure = CalculateSystemPressure(particles),
                SystemVolume = CalculateSystemVolume(particles),
                NumberOfParticles = particles.Count,
                SystemMass = CalculateSystemMass(particles),
                SystemEnergy = CalculateSystemEnergy(particles),
                SystemMomentum = CalculateSystemMomentum(particles),
                SystemAngularMomentum = CalculateSystemAngularMomentum(particles),
                Microstates = CalculateMicrostates(particles),
                Macrostates = CalculateMacrostates(particles),
                PartitionFunction = CalculatePartitionFunction(particles),
                DensityOfStates = CalculateDensityOfStates(particles),
                PhaseSpace = CalculatePhaseSpace(particles)
            };

            return system;
        }

        /// <summary>
        /// إنشاء جسيم حراري لغوي
        /// </summary>
        private LinguisticThermodynamicParticle CreateThermodynamicParticle(string word, int position)
        {
            return new LinguisticThermodynamicParticle
            {
                Word = word,
                Position = position,
                Mass = CalculateParticleMass(word),
                Velocity = CalculateParticleVelocity(word, position),
                Temperature = CalculateParticleTemperature(word, position),
                Pressure = CalculateParticlePressure(word, position),
                Volume = CalculateParticleVolume(word),
                InternalEnergy = CalculateParticleInternalEnergy(word, position),
                KineticEnergy = CalculateParticleKineticEnergy(word, position),
                PotentialEnergy = CalculateParticlePotentialEnergy(word, position),
                Entropy = CalculateParticleEntropy(word),
                Enthalpy = CalculateParticleEnthalpy(word),
                GibbsFreeEnergy = CalculateParticleGibbsFreeEnergy(word),
                ChemicalPotential = CalculateParticleChemicalPotential(word),
                HeatCapacity = CalculateParticleHeatCapacity(word),
                DegreesOfFreedom = CalculateDegreesOfFreedom(word),
                QuantumStates = CalculateQuantumStates(word),
                ThermalWavelength = CalculateThermalWavelength(word),
                MeanFreePath = CalculateMeanFreePath(word),
                CollisionFrequency = CalculateCollisionFrequency(word),
                ThermalConductivity = CalculateThermalConductivity(word),
                SpecificHeat = CalculateSpecificHeat(word)
            };
        }

        /// <summary>
        /// حساب انتروبيا النظام
        /// </summary>
        private SystemEntropy CalculateSystemEntropy(LinguisticThermodynamicSystem system)
        {
            var configurationalEntropy = CalculateConfigurationalEntropy(system);
            var thermalEntropy = CalculateThermalEntropy(system);
            var mixingEntropy = CalculateMixingEntropy(system);
            var quantumEntropy = CalculateQuantumEntropy(system);
            var informationEntropy = CalculateInformationEntropy(system);

            var totalEntropy = configurationalEntropy + thermalEntropy + mixingEntropy + quantumEntropy + informationEntropy;

            return new SystemEntropy
            {
                TotalEntropy = totalEntropy,
                ConfigurationalEntropy = configurationalEntropy,
                ThermalEntropy = thermalEntropy,
                MixingEntropy = mixingEntropy,
                QuantumEntropy = quantumEntropy,
                InformationEntropy = informationEntropy,
                EntropyDensity = totalEntropy / system.SystemVolume,
                EntropyProduction = CalculateEntropyProduction(system),
                EntropyFlow = CalculateEntropyFlow(system),
                EntropyGradient = CalculateEntropyGradient(system),
                MaxEntropy = CalculateMaxEntropy(system),
                RelativeEntropy = CalculateRelativeEntropy(system),
                MutualInformation = CalculateMutualInformation(system),
                EntanglementEntropy = CalculateEntanglementEntropy(system)
            };
        }

        /// <summary>
        /// حساب محتوى النظام
        /// </summary>
        private SystemEnthalpy CalculateSystemEnthalpy(LinguisticThermodynamicSystem system)
        {
            var totalInternalEnergy = system.Particles.Sum(p => p.InternalEnergy);
            var totalPressure = system.SystemPressure;
            var totalVolume = system.SystemVolume;
            var totalEnthalpy = totalInternalEnergy + totalPressure * totalVolume;

            return new SystemEnthalpy
            {
                TotalEnthalpy = totalEnthalpy,
                InternalEnergyComponent = totalInternalEnergy,
                PressureVolumeWork = totalPressure * totalVolume,
                EnthalpyDensity = totalEnthalpy / system.SystemVolume,
                EnthalpyFlow = CalculateEnthalpyFlow(system),
                EnthalpyGradient = CalculateEnthalpyGradient(system),
                EnthalpyProduction = CalculateEnthalpyProduction(system),
                SpecificEnthalpy = totalEnthalpy / system.SystemMass,
                MolarEnthalpy = totalEnthalpy / system.NumberOfParticles,
                FormationEnthalpy = CalculateFormationEnthalpy(system),
                ReactionEnthalpy = CalculateReactionEnthalpy(system),
                PhaseTransitionEnthalpy = CalculatePhaseTransitionEnthalpy(system)
            };
        }

        /// <summary>
        /// إيجاد التوازن الحراري
        /// </summary>
        private ThermalEquilibrium FindThermalEquilibrium(LinguisticThermodynamicSystem system)
        {
            var equilibriumTemperature = CalculateEquilibriumTemperature(system);
            var equilibriumPressure = CalculateEquilibriumPressure(system);
            var equilibriumVolume = CalculateEquilibriumVolume(system);
            var chemicalEquilibrium = CheckChemicalEquilibrium(system);
            var mechanicalEquilibrium = CheckMechanicalEquilibrium(system);
            var thermalEquilibrium = CheckThermalEquilibrium(system);

            return new ThermalEquilibrium
            {
                EquilibriumTemperature = equilibriumTemperature,
                EquilibriumPressure = equilibriumPressure,
                EquilibriumVolume = equilibriumVolume,
                ChemicalEquilibrium = chemicalEquilibrium,
                MechanicalEquilibrium = mechanicalEquilibrium,
                IsThermalEquilibrium = thermalEquilibrium,
                EquilibriumType = DetermineEquilibriumType(system),
                Stability = CheckEquilibriumStability(system),
                RelaxationTime = CalculateRelaxationTime(system),
                ApproachToEquilibrium = CalculateApproachToEquilibrium(system),
                Fluctuations = CalculateEquilibriumFluctuations(system),
                ResponseFunctions = CalculateResponseFunctions(system),
                CorrelationFunctions = CalculateCorrelationFunctions(system),
                Susceptibility = CalculateSusceptibility(system)
            };
        }

        /// <summary>
        /// حساب تدفق الحرارة
        /// </summary>
        private HeatFlowSimulation CalculateHeatFlow(LinguisticThermodynamicSystem system)
        {
            var temperatureGradient = CalculateTemperatureGradient(system);
            var heatFlux = CalculateHeatFlux(system, temperatureGradient);
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            var convection = CalculateConvection(system);
            var radiation = CalculateRadiation(system);
            var conduction = CalculateConduction(system);

            return new HeatFlowSimulation
            {
                TemperatureGradient = temperatureGradient,
                HeatFlux = heatFlux,
                ThermalConductivity = thermalConductivity,
                Convection = convection,
                Radiation = radiation,
                Conduction = conduction,
                HeatTransferCoefficient = CalculateHeatTransferCoefficient(system),
                NusseltNumber = CalculateNusseltNumber(system),
                PrandtlNumber = CalculatePrandtlNumber(system),
                ReynoldsNumber = CalculateReynoldsNumber(system),
                BiotNumber = CalculateBiotNumber(system),
                FourierNumber = CalculateFourierNumber(system),
                PecletNumber = CalculatePecletNumber(system),
                StantonNumber = CalculateStantonNumber(system)
            };
        }

        // دوال مساعدة للحسابات الحرارية

        private double CalculateParticleMass(string word)
        {
            return word.Length * 0.1 + word.Distinct().Count() * 0.05;
        }

        private double CalculateParticleVelocity(string word, int position)
        {
            var thermalVelocity = Math.Sqrt(2 * _boltzmannConstant * _linguisticTemperatureScale / CalculateParticleMass(word));
            var directionalComponent = position * 0.01;
            return thermalVelocity + directionalComponent;
        }

        private double CalculateParticleTemperature(string word, int position)
        {
            var baseTemperature = _linguisticTemperatureScale;
            var semanticHeat = CalculateSemanticHeat(word);
            var positionEffect = position * 0.5;
            return baseTemperature + semanticHeat + positionEffect;
        }

        private double CalculateParticlePressure(string word, int position)
        {
            var temperature = CalculateParticleTemperature(word, position);
            var volume = CalculateParticleVolume(word);
            var particleCount = 1.0;
            return particleCount * _boltzmannConstant * temperature / volume;
        }

        private double CalculateParticleVolume(string word)
        {
            return Math.Pow(word.Length, 3) * 0.001;
        }

        private double CalculateParticleInternalEnergy(string word, int position)
        {
            var kineticEnergy = CalculateParticleKineticEnergy(word, position);
            var potentialEnergy = CalculateParticlePotentialEnergy(word, position);
            var degreesOfFreedom = CalculateDegreesOfFreedom(word);
            return kineticEnergy + potentialEnergy + 0.5 * degreesOfFreedom * _boltzmannConstant * CalculateParticleTemperature(word, position);
        }

        private double CalculateParticleKineticEnergy(string word, int position)
        {
            var velocity = CalculateParticleVelocity(word, position);
            var mass = CalculateParticleMass(word);
            return 0.5 * mass * velocity * velocity;
        }

        private double CalculateParticlePotentialEnergy(string word, int position)
        {
            var mass = CalculateParticleMass(word);
            var height = position * 0.1;
            return mass * 9.81 * height; // Gravitational potential energy
        }

        private double CalculateParticleEntropy(string word)
        {
            var complexity = word.Distinct().Count();
            var length = word.Length;
            return _boltzmannConstant * Math.Log(complexity * length);
        }

        private double CalculateParticleEnthalpy(string word)
        {
            var internalEnergy = CalculateParticleInternalEnergy(word, 0);
            var pressure = CalculateParticlePressure(word, 0);
            var volume = CalculateParticleVolume(word);
            return internalEnergy + pressure * volume;
        }

        private double CalculateParticleGibbsFreeEnergy(string word)
        {
            var enthalpy = CalculateParticleEnthalpy(word);
            var temperature = CalculateParticleTemperature(word, 0);
            var entropy = CalculateParticleEntropy(word);
            return enthalpy - temperature * entropy;
        }

        private double CalculateParticleChemicalPotential(string word)
        {
            var gibbsFreeEnergy = CalculateParticleGibbsFreeEnergy(word);
            return gibbsFreeEnergy; // For single particle
        }

        private double CalculateParticleHeatCapacity(string word)
        {
            var degreesOfFreedom = CalculateDegreesOfFreedom(word);
            return 0.5 * degreesOfFreedom * _boltzmannConstant;
        }

        private int CalculateDegreesOfFreedom(string word)
        {
            // 3 translational + rotational (if word is long enough) + vibrational
            var translational = 3;
            var rotational = word.Length > 4 ? 3 : 0;
            var vibrational = word.Length > 6 ? word.Length - 6 : 0;
            return translational + rotational + vibrational;
        }

        private List<QuantumThermodynamicState> CalculateQuantumStates(string word)
        {
            var states = new List<QuantumThermodynamicState>();
            var maxQuantumNumber = word.Length;
            
            for (int n = 1; n <= maxQuantumNumber; n++)
            {
                states.Add(new QuantumThermodynamicState
                {
                    PrincipalQuantumNumber = n,
                    Energy = CalculateQuantumEnergy(n, word),
                    Degeneracy = CalculateDegeneracy(n),
                    OccupancyProbability = CalculateOccupancyProbability(n, word)
                });
            }
            
            return states;
        }

        private double CalculateQuantumEnergy(int n, string word)
        {
            var mass = CalculateParticleMass(word);
            return -13.6 / (n * n) * mass / 1.0; // Simplified hydrogen-like energy levels
        }

        private int CalculateDegeneracy(int n)
        {
            return n * n; // Simplified degeneracy
        }

        private double CalculateOccupancyProbability(int n, string word)
        {
            var temperature = CalculateParticleTemperature(word, 0);
            var energy = CalculateQuantumEnergy(n, word);
            return Math.Exp(-energy / (_boltzmannConstant * temperature));
        }

        private double CalculateThermalWavelength(string word)
        {
            var mass = CalculateParticleMass(word);
            var temperature = CalculateParticleTemperature(word, 0);
            return Math.Sqrt(2 * Math.PI * _boltzmannConstant * temperature / (mass * 1e-26)); // Simplified
        }

        private double CalculateMeanFreePath(string word)
        {
            var volume = CalculateParticleVolume(word);
            var crossSection = Math.PI * Math.Pow(word.Length * 0.1, 2);
            return 1.0 / (Math.Sqrt(2) * crossSection * Math.Pow(1.0 / volume, 1.0/3.0));
        }

        private double CalculateCollisionFrequency(string word)
        {
            var velocity = CalculateParticleVelocity(word, 0);
            var meanFreePath = CalculateMeanFreePath(word);
            return velocity / meanFreePath;
        }

        private double CalculateThermalConductivity(string word)
        {
            var heatCapacity = CalculateParticleHeatCapacity(word);
            var velocity = CalculateParticleVelocity(word, 0);
            var meanFreePath = CalculateMeanFreePath(word);
            var density = CalculateParticleMass(word) / CalculateParticleVolume(word);
            return (1.0/3.0) * density * heatCapacity * velocity * meanFreePath;
        }

        private double CalculateSpecificHeat(string word)
        {
            var heatCapacity = CalculateParticleHeatCapacity(word);
            var mass = CalculateParticleMass(word);
            return heatCapacity / mass;
        }

        private double CalculateSystemTemperature(List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Average(p => p.Temperature);
        }

        private double CalculateSystemPressure(List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Sum(p => p.Pressure);
        }

        private double CalculateSystemVolume(List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Sum(p => p.Volume);
        }

        private double CalculateSystemMass(List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Sum(p => p.Mass);
        }

        private double CalculateSystemEnergy(List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Sum(p => p.InternalEnergy);
        }

        private double CalculateSystemMomentum(List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Sum(p => p.Mass * p.Velocity);
        }

        private double CalculateSystemAngularMomentum(List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Sum(p => p.Mass * p.Velocity * p.Position);
        }

        private List<Microstate> CalculateMicrostates(List<LinguisticThermodynamicParticle> particles)
        {
            var microstates = new List<Microstate>();
            var totalMicrostates = Math.Pow(2, particles.Count); // Simplified
            
            for (int i = 0; i < Math.Min(totalMicrostates, 1000); i++)
            {
                microstates.Add(new Microstate
                {
                    Index = i,
                    Energy = CalculateMicrostateEnergy(i, particles),
                    Probability = CalculateMicrostateProbability(i, particles),
                    Degeneracy = CalculateMicrostateDegeneracy(i, particles)
                });
            }
            
            return microstates;
        }

        private double CalculateMicrostateEnergy(int index, List<LinguisticThermodynamicParticle> particles)
        {
            return particles.Sum(p => p.InternalEnergy) * (1 + index * 0.01);
        }

        private double CalculateMicrostateProbability(int index, List<LinguisticThermodynamicParticle> particles)
        {
            var energy = CalculateMicrostateEnergy(index, particles);
            var temperature = CalculateSystemTemperature(particles);
            return Math.Exp(-energy / (_boltzmannConstant * temperature));
        }

        private int CalculateMicrostateDegeneracy(int index, List<LinguisticThermodynamicParticle> particles)
        {
            return (int)Math.Pow(2, particles.Count / 10); // Simplified degeneracy
        }

        private List<Macrostate> CalculateMacrostates(List<LinguisticThermodynamicParticle> particles)
        {
            var macrostates = new List<Macrostate>();
            
            // Group by energy levels
            var energyGroups = particles.GroupBy(p => (int)p.InternalEnergy);
            
            foreach (var group in energyGroups)
            {
                macrostates.Add(new Macrostate
                {
                    EnergyLevel = group.Key,
                    ParticleCount = group.Count(),
                    TotalEnergy = group.Sum(p => p.InternalEnergy),
                    Temperature = group.Average(p => p.Temperature),
                    Entropy = _boltzmannConstant * Math.Log(group.Count()),
                    MicrostateCount = (int)Math.Pow(2, group.Count())
                });
            }
            
            return macrostates;
        }

        private double CalculatePartitionFunction(List<LinguisticThermodynamicParticle> particles)
        {
            var temperature = CalculateSystemTemperature(particles);
            return particles.Sum(p => Math.Exp(-p.InternalEnergy / (_boltzmannConstant * temperature)));
        }

        private DensityOfStates CalculateDensityOfStates(List<LinguisticThermodynamicParticle> particles)
        {
            var energies = particles.Select(p => p.InternalEnergy).ToList();
            var minEnergy = energies.Min();
            var maxEnergy = energies.Max();
            var energyBins = 20;
            var binWidth = (maxEnergy - minEnergy) / energyBins;
            
            var density = new double[energyBins];
            var energyValues = new double[energyBins];
            
            for (int i = 0; i < energyBins; i++)
            {
                var binMin = minEnergy + i * binWidth;
                var binMax = binMin + binWidth;
                energyValues[i] = (binMin + binMax) / 2;
                density[i] = energies.Count(e => e >= binMin && e < binMax);
            }
            
            return new DensityOfStates
            {
                EnergyValues = energyValues,
                Density = density,
                TotalStates = particles.Count,
                AverageEnergy = energies.Average(),
                EnergySpread = Math.Sqrt(energies.Average(e => Math.Pow(e - energies.Average(), 2)))
            };
        }

        private PhaseSpace CalculatePhaseSpace(List<LinguisticThermodynamicParticle> particles)
        {
            var positions = particles.Select(p => (double)p.Position).ToList();
            var momenta = particles.Select(p => p.Mass * p.Velocity).ToList();
            
            return new PhaseSpace
            {
                Positions = positions,
                Momenta = momenta,
                PhaseSpaceVolume = CalculatePhaseSpaceVolume(particles),
                LiouvilleTheorem = CheckLiouvilleTheorem(particles),
                Ergodicity = CheckErgodicity(particles),
                Mixing = CheckMixing(particles),
                RecurrenceTime = CalculateRecurrenceTime(particles)
            };
        }

        private double CalculatePhaseSpaceVolume(List<LinguisticThermodynamicParticle> particles)
        {
            var positionVolume = particles.Max(p => (double)p.Position) - particles.Min(p => (double)p.Position);
            var momentumVolume = particles.Max(p => p.Mass * p.Velocity) - particles.Min(p => p.Mass * p.Velocity);
            return positionVolume * momentumVolume;
        }

        private bool CheckLiouvilleTheorem(List<LinguisticThermodynamicParticle> particles)
        {
            // Simplified check - in reality would need to track phase space density evolution
            return true;
        }

        private bool CheckErgodicity(List<LinguisticThermodynamicParticle> particles)
        {
            // Simplified ergodicity check
            var timeAverage = particles.Average(p => p.Temperature);
            var ensembleAverage = CalculateSystemTemperature(particles);
            return Math.Abs(timeAverage - ensembleAverage) < 0.01;
        }

        private bool CheckMixing(List<LinguisticThermodynamicParticle> particles)
        {
            // Simplified mixing check
            return particles.Count > 10;
        }

        private double CalculateRecurrenceTime(List<LinguisticThermodynamicParticle> particles)
        {
            var phaseSpaceVolume = CalculatePhaseSpaceVolume(particles);
            return phaseSpaceVolume * 1e-10; // Simplified recurrence time
        }

        private double CalculateSemanticHeat(string word)
        {
            var religiousWords = new[] { "الله", "القرآن", "الإسلام", "النبي", "الصلاة" };
            var scientificWords = new[] { "العلم", "الفيزياء", "الكيمياء", "الرياضيات" };
            
            if (religiousWords.Contains(word)) return 50.0;
            if (scientificWords.Contains(word)) return 30.0;
            if (word.Length > 6) return 20.0;
            return 10.0;
        }

        private double CalculateConfigurationalEntropy(LinguisticThermodynamicSystem system)
        {
            var particleTypes = system.Particles.GroupBy(p => p.Word.Length).ToList();
            return _boltzmannConstant * particleTypes.Sum(g => 
            {
                var count = g.Count();
                var total = system.Particles.Count;
                return -count / total * Math.Log(count / total);
            });
        }

        private double CalculateThermalEntropy(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var heatCapacity = system.Particles.Sum(p => p.HeatCapacity);
            return heatCapacity * Math.Log(temperature / 100.0); // Simplified
        }

        private double CalculateMixingEntropy(LinguisticThermodynamicSystem system)
        {
            var uniqueWords = system.Particles.Select(p => p.Word).Distinct().Count();
            var totalWords = system.Particles.Count;
            return _boltzmannConstant * Math.Log(Math.Pow(uniqueWords, totalWords));
        }

        private double CalculateQuantumEntropy(LinguisticThermodynamicSystem system)
        {
            return system.Particles.Sum(p => 
            {
                var quantumStates = p.QuantumStates;
                var probabilities = quantumStates.Select(s => s.OccupancyProbability).ToList();
                var totalProb = probabilities.Sum();
                return -_boltzmannConstant * probabilities.Where(pr => pr > 0).Sum(pr => 
                    pr / totalProb * Math.Log(pr / totalProb));
            });
        }

        private double CalculateInformationEntropy(LinguisticThermodynamicSystem system)
        {
            var words = system.Particles.Select(p => p.Word).ToList();
            var uniqueChars = words.SelectMany(w => w).Distinct().Count();
            var totalChars = words.Sum(w => w.Length);
            
            return -_boltzmannConstant * uniqueChars / totalChars * Math.Log(uniqueChars / totalChars);
        }

        private double CalculateEntropyProduction(LinguisticThermodynamicSystem system)
        {
            var temperatureGradient = CalculateTemperatureGradient(system);
            var heatFlux = CalculateHeatFlux(system, temperatureGradient);
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            
            // Calculate average values for arrays
            var avgHeatFlux = heatFlux.Average();
            var avgTemperatureGradient = temperatureGradient.Average();
            
            return avgHeatFlux * avgTemperatureGradient / (thermalConductivity * system.SystemTemperature * system.SystemTemperature);
        }

        private double CalculateEntropyFlow(LinguisticThermodynamicSystem system)
        {
            var heatFlow = CalculateHeatFlow(system);
            return heatFlow.HeatFlux.Sum() / system.SystemTemperature;
        }

        private double CalculateEntropyGradient(LinguisticThermodynamicSystem system)
        {
            var entropies = system.Particles.Select(p => p.Entropy).ToList();
            if (entropies.Count < 2) return 0.0;
            
            var gradient = 0.0;
            for (int i = 1; i < entropies.Count; i++)
            {
                gradient += Math.Abs(entropies[i] - entropies[i-1]);
            }
            
            return gradient / (entropies.Count - 1);
        }

        private double CalculateMaxEntropy(LinguisticThermodynamicSystem system)
        {
            return _boltzmannConstant * Math.Log(system.Microstates.Count);
        }

        private double CalculateRelativeEntropy(LinguisticThermodynamicSystem system)
        {
            var actualEntropy = system.Particles.Sum(p => p.Entropy);
            var maxEntropy = CalculateMaxEntropy(system);
            return actualEntropy / maxEntropy;
        }

        private double CalculateMutualInformation(LinguisticThermodynamicSystem system)
        {
            // Simplified mutual information calculation
            return system.Particles.Average(p => p.Entropy) * 0.1;
        }

        private double CalculateEntanglementEntropy(LinguisticThermodynamicSystem system)
        {
            // Simplified entanglement entropy
            return system.Particles.Count * _boltzmannConstant * Math.Log(2) * 0.1;
        }

        private double CalculateEnthalpyFlow(LinguisticThermodynamicSystem system)
        {
            var totalEnthalpy = system.Particles.Sum(p => p.Enthalpy);
            return totalEnthalpy * 0.1; // Simplified flow rate
        }

        private double CalculateEnthalpyGradient(LinguisticThermodynamicSystem system)
        {
            var enthalpies = system.Particles.Select(p => p.Enthalpy).ToList();
            if (enthalpies.Count < 2) return 0.0;
            
            var gradient = 0.0;
            for (int i = 1; i < enthalpies.Count; i++)
            {
                gradient += Math.Abs(enthalpies[i] - enthalpies[i-1]);
            }
            
            return gradient / (enthalpies.Count - 1);
        }

        private double CalculateEnthalpyProduction(LinguisticThermodynamicSystem system)
        {
            return system.Particles.Sum(p => p.Enthalpy) * 0.01; // Simplified production rate
        }

        private double CalculateFormationEnthalpy(LinguisticThermodynamicSystem system)
        {
            return system.Particles.Sum(p => p.Enthalpy) / system.Particles.Count;
        }

        private double CalculateReactionEnthalpy(LinguisticThermodynamicSystem system)
        {
            // Simplified reaction enthalpy
            return system.Particles.Sum(p => p.Enthalpy) * 0.05;
        }

        private double CalculatePhaseTransitionEnthalpy(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            if (temperature > 400) return 100.0; // Vaporization
            if (temperature > 273) return 10.0;  // Melting
            return 1.0; // Solid
        }

        private TemperatureDistribution CalculateTemperatureDistribution(LinguisticThermodynamicSystem system)
        {
            var temperatures = system.Particles.Select(p => p.Temperature).ToList();
            
            return new TemperatureDistribution
            {
                Temperatures = temperatures,
                AverageTemperature = temperatures.Average(),
                MaxTemperature = temperatures.Max(),
                MinTemperature = temperatures.Min(),
                TemperatureGradient = CalculateTemperatureGradient(system),
                ThermalBoundaryLayer = CalculateThermalBoundaryLayer(system),
                HotSpots = FindHotSpots(system),
                ColdSpots = FindColdSpots(system),
                ThermalWaves = DetectThermalWaves(system),
                TemperatureFluctuations = CalculateTemperatureFluctuations(system)
            };
        }

        private PressureDistribution CalculatePressureDistribution(LinguisticThermodynamicSystem system)
        {
            var pressures = system.Particles.Select(p => p.Pressure).ToList();
            
            return new PressureDistribution
            {
                Pressures = pressures,
                AveragePressure = pressures.Average(),
                MaxPressure = pressures.Max(),
                MinPressure = pressures.Min(),
                PressureGradient = CalculatePressureGradient(system),
                PressureWaves = DetectPressureWaves(system),
                PressureFluctuations = CalculatePressureFluctuations(system),
                AcousticModes = CalculateAcousticModes(system),
                ShockWaves = DetectShockWaves(system)
            };
        }

        private VolumeDistribution CalculateVolumeDistribution(LinguisticThermodynamicSystem system)
        {
            var volumes = system.Particles.Select(p => p.Volume).ToList();
            
            return new VolumeDistribution
            {
                Volumes = volumes,
                TotalVolume = volumes.Sum(),
                AverageVolume = volumes.Average(),
                VolumeFraction = volumes.Select(v => v / volumes.Sum()).ToList(),
                Compressibility = CalculateCompressibility(system),
                BulkModulus = CalculateBulkModulus(system),
                VolumeFluctuations = CalculateVolumeFluctuations(system),
                ExpansionCoefficient = CalculateThermalExpansion(system)
            };
        }

        private InternalEnergy CalculateInternalEnergy(LinguisticThermodynamicSystem system)
        {
            var totalInternalEnergy = system.Particles.Sum(p => p.InternalEnergy);
            var kineticEnergy = system.Particles.Sum(p => p.KineticEnergy);
            var potentialEnergy = system.Particles.Sum(p => p.PotentialEnergy);
            
            return new InternalEnergy
            {
                TotalInternalEnergy = totalInternalEnergy,
                KineticEnergy = kineticEnergy,
                PotentialEnergy = potentialEnergy,
                EnergyDensity = totalInternalEnergy / system.SystemVolume,
                EnergyGradient = CalculateEnergyGradient(system),
                EnergyFlow = CalculateEnergyFlow(system),
                EnergyProduction = CalculateEnergyProduction(system),
                EnergyFluctuations = CalculateEnergyFluctuations(system)
            };
        }

        private GibbsFreeEnergy CalculateGibbsFreeEnergy(LinguisticThermodynamicSystem system)
        {
            var totalGibbsEnergy = system.Particles.Sum(p => p.GibbsFreeEnergy);
            
            return new GibbsFreeEnergy
            {
                TotalGibbsFreeEnergy = totalGibbsEnergy,
                GibbsEnergyDensity = totalGibbsEnergy / system.SystemVolume,
                ChemicalPotential = totalGibbsEnergy / system.NumberOfParticles,
                Spontaneity = totalGibbsEnergy < 0,
                EquilibriumConstant = Math.Exp(-totalGibbsEnergy / (_boltzmannConstant * system.SystemTemperature)),
                ReactionQuotient = CalculateReactionQuotient(system)
            };
        }

        private HelmholtzFreeEnergy CalculateHelmholtzFreeEnergy(LinguisticThermodynamicSystem system)
        {
            var totalInternalEnergy = system.Particles.Sum(p => p.InternalEnergy);
            var totalEntropy = system.Particles.Sum(p => p.Entropy);
            var temperature = system.SystemTemperature;
            var helmholtzEnergy = totalInternalEnergy - temperature * totalEntropy;
            
            return new HelmholtzFreeEnergy
            {
                TotalHelmholtzFreeEnergy = helmholtzEnergy,
                HelmholtzEnergyDensity = helmholtzEnergy / system.SystemVolume,
                WorkFunction = helmholtzEnergy,
                PartitionFunction = system.PartitionFunction,
                CanonicalEnsemble = true,
                FluctuationDissipation = CalculateFluctuationDissipation(system)
            };
        }

        private ChemicalPotential CalculateChemicalPotential(LinguisticThermodynamicSystem system)
        {
            var totalChemicalPotential = system.Particles.Sum(p => p.ChemicalPotential);
            
            return new ChemicalPotential
            {
                TotalChemicalPotential = totalChemicalPotential,
                AverageChemicalPotential = totalChemicalPotential / system.NumberOfParticles,
                ChemicalPotentialGradient = CalculateChemicalPotentialGradient(system),
                DiffusionCoefficient = CalculateDiffusionCoefficient(system),
                Fugacity = CalculateFugacity(system),
                Activity = CalculateActivity(system),
                StandardChemicalPotential = CalculateStandardChemicalPotential(system)
            };
        }

        private List<PhaseTransition> DetectPhaseTransitions(LinguisticThermodynamicSystem system)
        {
            var transitions = new List<PhaseTransition>();
            var temperature = system.SystemTemperature;
            var pressure = system.SystemPressure;
            
            // Check for various phase transitions based on temperature and pressure
            if (temperature > 500)
            {
                transitions.Add(new PhaseTransition
                {
                    Type = PhaseTransitionType.Vaporization,
                    Temperature = temperature,
                    Pressure = pressure,
                    LatentHeat = 100.0,
                    TransitionOrder = 1,
                    CriticalPoint = false
                });
            }
            else if (temperature > 273)
            {
                transitions.Add(new PhaseTransition
                {
                    Type = PhaseTransitionType.Melting,
                    Temperature = temperature,
                    Pressure = pressure,
                    LatentHeat = 10.0,
                    TransitionOrder = 1,
                    CriticalPoint = false
                });
            }
            else if (temperature < 100)
            {
                transitions.Add(new PhaseTransition
                {
                    Type = PhaseTransitionType.Freezing,
                    Temperature = temperature,
                    Pressure = pressure,
                    LatentHeat = -10.0,
                    TransitionOrder = 1,
                    CriticalPoint = false
                });
            }
            
            return transitions;
        }

        private List<ThermodynamicProcess> IdentifyThermodynamicProcesses(LinguisticThermodynamicSystem system)
        {
            var processes = new List<ThermodynamicProcess>();
            
            // Isothermal process
            processes.Add(new ThermodynamicProcess
            {
                Type = ProcessType.Isothermal,
                InitialTemperature = system.SystemTemperature,
                FinalTemperature = system.SystemTemperature,
                WorkDone = CalculateIsothermalWork(system),
                HeatTransfer = CalculateIsothermalHeat(system),
                InternalEnergyChange = 0
            });
            
            // Adiabatic process
            processes.Add(new ThermodynamicProcess
            {
                Type = ProcessType.Adiabatic,
                InitialTemperature = system.SystemTemperature,
                FinalTemperature = system.SystemTemperature * 0.8,
                WorkDone = CalculateAdiabaticWork(system),
                HeatTransfer = 0,
                InternalEnergyChange = CalculateAdiabaticInternalEnergyChange(system)
            });
            
            // Isobaric process
            processes.Add(new ThermodynamicProcess
            {
                Type = ProcessType.Isobaric,
                InitialTemperature = system.SystemTemperature,
                FinalTemperature = system.SystemTemperature * 1.2,
                WorkDone = CalculateIsobaricWork(system),
                HeatTransfer = CalculateIsobaricHeat(system),
                InternalEnergyChange = CalculateIsobaricInternalEnergyChange(system)
            });
            
            return processes;
        }

        private HeatCapacity CalculateHeatCapacity(LinguisticThermodynamicSystem system)
        {
            var totalHeatCapacity = system.Particles.Sum(p => p.HeatCapacity);
            var constantPressureHeatCapacity = totalHeatCapacity * 1.1; // Cp > Cv
            var constantVolumeHeatCapacity = totalHeatCapacity;
            
            return new HeatCapacity
            {
                ConstantPressureHeatCapacity = constantPressureHeatCapacity,
                ConstantVolumeHeatCapacity = constantVolumeHeatCapacity,
                HeatCapacityRatio = constantPressureHeatCapacity / constantVolumeHeatCapacity,
                SpecificHeatCapacity = totalHeatCapacity / system.SystemMass,
                MolarHeatCapacity = totalHeatCapacity / system.NumberOfParticles,
                TemperatureDependence = CalculateHeatCapacityTemperatureDependence(system),
                DebyeTemperature = CalculateDebyeTemperature(system),
                EinsteinTemperature = CalculateEinsteinTemperature(system)
            };
        }

        private Compressibility CalculateCompressibility(LinguisticThermodynamicSystem system)
        {
            var isothermalCompressibility = 1.0 / (system.SystemPressure + 1.0);
            var adiabaticCompressibility = isothermalCompressibility * 0.7; // κS < κT
            
            return new Compressibility
            {
                IsothermalCompressibility = isothermalCompressibility,
                AdiabaticCompressibility = adiabaticCompressibility,
                BulkModulus = 1.0 / isothermalCompressibility,
                YoungModulus = CalculateYoungModulus(system),
                ShearModulus = CalculateShearModulus(system),
                PoissonRatio = CalculatePoissonRatio(system)
            };
        }

        private ThermalExpansion CalculateThermalExpansion(LinguisticThermodynamicSystem system)
        {
            var linearExpansion = 1e-5; // Typical value
            var volumetricExpansion = 3 * linearExpansion;
            
            return new ThermalExpansion
            {
                LinearExpansionCoefficient = linearExpansion,
                VolumetricExpansionCoefficient = volumetricExpansion,
                AreaExpansionCoefficient = 2 * linearExpansion,
                TemperatureDependence = CalculateExpansionTemperatureDependence(system),
                ThermalStrain = CalculateThermalStrain(system),
                ThermalStress = CalculateThermalStress(system)
            };
        }

        // دول مساعدة إضافية

        /// <summary>
        /// Calculate temperature gradient in the system
        /// </summary>
        private double[] CalculateTemperatureGradient(LinguisticThermodynamicSystem system)
        {
            var temperatures = system.Particles.Select(p => p.Temperature).ToArray();
            var gradient = new double[temperatures.Length];
            
            for (int i = 1; i < temperatures.Length - 1; i++)
            {
                gradient[i] = (temperatures[i+1] - temperatures[i-1]) / 2.0;
            }
            
            gradient[0] = temperatures[1] - temperatures[0];
            gradient[temperatures.Length - 1] = temperatures[temperatures.Length - 1] - temperatures[temperatures.Length - 2];
            
            return gradient;
        }

        private double[] CalculateHeatFlux(LinguisticThermodynamicSystem system, double[] temperatureGradient)
        {
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            return temperatureGradient.Select(g => -thermalConductivity * g).ToArray();
        }

        private double CalculateSystemThermalConductivity(LinguisticThermodynamicSystem system)
        {
            return system.Particles.Average(p => p.ThermalConductivity);
        }

        private Convection CalculateConvection(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var gravity = 9.81;
            var thermalExpansion = 1e-5;
            var kinematicViscosity = 1e-6;
            var thermalDiffusivity = 1e-7;
            
            var rayleighNumber = gravity * thermalExpansion * temperature * Math.Pow(system.SystemVolume, 3) / 
                               (kinematicViscosity * thermalDiffusivity);
            
            return new Convection
            {
                RayleighNumber = rayleighNumber,
                NusseltNumber = Math.Pow(rayleighNumber, 0.25),
                ConvectionType = rayleighNumber > 1700 ? ConvectionType.Natural : ConvectionType.Forced,
                HeatTransferCoefficient = CalculateConvectionHeatTransferCoefficient(system),
                BoundaryLayerThickness = CalculateBoundaryLayerThickness(system)
            };
        }

        private Radiation CalculateRadiation(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var stefanBoltzmannConstant = 5.67e-8;
            var emissivity = 0.9;
            
            return new Radiation
            {
                Temperature = temperature,
                Emissivity = emissivity,
                RadiatedPower = emissivity * stefanBoltzmannConstant * Math.Pow(temperature, 4),
                Wavelength = 2.898e-3 / temperature, // Wien's displacement law
                BlackbodyRadiation = true,
                ViewFactor = 1.0
            };
        }

        private Conduction CalculateConduction(LinguisticThermodynamicSystem system)
        {
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            var temperatureGradient = CalculateTemperatureGradient(system);
            var heatFlux = CalculateHeatFlux(system, temperatureGradient);
            
            return new Conduction
            {
                ThermalConductivity = thermalConductivity,
                TemperatureGradient = temperatureGradient,
                HeatFlux = heatFlux,
                FourierLaw = true,
                ThermalResistance = CalculateThermalResistance(system),
                ThermalDiffusivity = CalculateThermalDiffusivity(system)
            };
        }

        private double CalculateHeatTransferCoefficient(LinguisticThermodynamicSystem system)
        {
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            var characteristicLength = Math.Pow(system.SystemVolume, 1.0/3.0);
            return thermalConductivity / characteristicLength;
        }

        private double CalculateNusseltNumber(LinguisticThermodynamicSystem system)
        {
            var reynoldsNumber = CalculateReynoldsNumber(system);
            var prandtlNumber = CalculatePrandtlNumber(system);
            return 0.023 * Math.Pow(reynoldsNumber, 0.8) * Math.Pow(prandtlNumber, 0.4); // Dittus-Boelter equation
        }

        private double CalculatePrandtlNumber(LinguisticThermodynamicSystem system)
        {
            var kinematicViscosity = 1e-6;
            var thermalDiffusivity = CalculateThermalDiffusivity(system);
            return kinematicViscosity / thermalDiffusivity;
        }

        private double CalculateReynoldsNumber(LinguisticThermodynamicSystem system)
        {
            var averageVelocity = system.Particles.Average(p => p.Velocity);
            var characteristicLength = Math.Pow(system.SystemVolume, 1.0/3.0);
            var kinematicViscosity = 1e-6;
            return averageVelocity * characteristicLength / kinematicViscosity;
        }

        private double CalculateBiotNumber(LinguisticThermodynamicSystem system)
        {
            var heatTransferCoefficient = CalculateHeatTransferCoefficient(system);
            var characteristicLength = Math.Pow(system.SystemVolume, 1.0/3.0);
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            return heatTransferCoefficient * characteristicLength / thermalConductivity;
        }

        private double CalculateFourierNumber(LinguisticThermodynamicSystem system)
        {
            var thermalDiffusivity = CalculateThermalDiffusivity(system);
            var characteristicTime = 1.0; // Simplified
            var characteristicLength = Math.Pow(system.SystemVolume, 1.0/3.0);
            return thermalDiffusivity * characteristicTime / (characteristicLength * characteristicLength);
        }

        private double CalculatePecletNumber(LinguisticThermodynamicSystem system)
        {
            var reynoldsNumber = CalculateReynoldsNumber(system);
            var prandtlNumber = CalculatePrandtlNumber(system);
            return reynoldsNumber * prandtlNumber;
        }

        private double CalculateStantonNumber(LinguisticThermodynamicSystem system)
        {
            var nusseltNumber = CalculateNusseltNumber(system);
            var reynoldsNumber = CalculateReynoldsNumber(system);
            var prandtlNumber = CalculatePrandtlNumber(system);
            return nusseltNumber / (reynoldsNumber * prandtlNumber);
        }

        private double CalculateEquilibriumTemperature(LinguisticThermodynamicSystem system)
        {
            return system.SystemTemperature; // Already at equilibrium
        }

        private double CalculateEquilibriumPressure(LinguisticThermodynamicSystem system)
        {
            return system.SystemPressure; // Already at equilibrium
        }

        private double CalculateEquilibriumVolume(LinguisticThermodynamicSystem system)
        {
            return system.SystemVolume; // Already at equilibrium
        }

        private bool CheckChemicalEquilibrium(LinguisticThermodynamicSystem system)
        {
            var chemicalPotentials = system.Particles.Select(p => p.ChemicalPotential).ToList();
            var variance = chemicalPotentials.Average(cp => Math.Pow(cp - chemicalPotentials.Average(), 2));
            return variance < 0.01;
        }

        private bool CheckMechanicalEquilibrium(LinguisticThermodynamicSystem system)
        {
            var pressures = system.Particles.Select(p => p.Pressure).ToList();
            var variance = pressures.Average(p => Math.Pow(p - pressures.Average(), 2));
            return variance < 0.01;
        }

        private bool CheckThermalEquilibrium(LinguisticThermodynamicSystem system)
        {
            var temperatures = system.Particles.Select(p => p.Temperature).ToList();
            var variance = temperatures.Average(t => Math.Pow(t - temperatures.Average(), 2));
            return variance < 0.01;
        }

        private EquilibriumType DetermineEquilibriumType(LinguisticThermodynamicSystem system)
        {
            if (CheckChemicalEquilibrium(system) && CheckMechanicalEquilibrium(system) && CheckThermalEquilibrium(system))
                return EquilibriumType.Complete;
            if (CheckThermalEquilibrium(system))
                return EquilibriumType.Thermal;
            if (CheckMechanicalEquilibrium(system))
                return EquilibriumType.Mechanical;
            
            return EquilibriumType.None;
        }

        private EquilibriumStability CheckEquilibriumStability(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var pressure = system.SystemPressure;
            
            if (temperature > 500 || pressure > 1000)
                return EquilibriumStability.Unstable;
            if (temperature > 300 || pressure > 500)
                return EquilibriumStability.Metastable;
            
            return EquilibriumStability.Stable;
        }

        private double CalculateRelaxationTime(LinguisticThermodynamicSystem system)
        {
            var collisionFrequency = system.Particles.Average(p => p.CollisionFrequency);
            return 1.0 / collisionFrequency;
        }

        private ApproachToEquilibrium CalculateApproachToEquilibrium(LinguisticThermodynamicSystem system)
        {
            return new ApproachToEquilibrium
            {
                RelaxationTime = CalculateRelaxationTime(system),
                ExponentialDecay = true,
                TimeConstant = CalculateRelaxationTime(system),
                AsymptoticValue = system.SystemTemperature,
                InitialDeviation = 10.0,
                CurrentDeviation = 1.0
            };
        }

        private EquilibriumFluctuations CalculateEquilibriumFluctuations(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var heatCapacity = system.Particles.Sum(p => p.HeatCapacity);
            var temperatureFluctuation = Math.Sqrt(_boltzmannConstant * temperature * temperature / heatCapacity);
            
            return new EquilibriumFluctuations
            {
                TemperatureFluctuation = temperatureFluctuation,
                PressureFluctuation = CalculatePressureFluctuation(system),
                EnergyFluctuation = CalculateEnergyFluctuation(system),
                ParticleNumberFluctuation = CalculateParticleNumberFluctuation(system),
                VolumeFluctuation = CalculateVolumeFluctuation(system)
            };
        }

        private double CalculatePressureFluctuation(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var volume = system.Particles.Sum(p => p.Volume);
            var particleCount = system.Particles.Count;
            
            // Simplified pressure fluctuation calculation
            return Math.Sqrt(_boltzmannConstant * temperature * particleCount / (volume * volume));
        }

        private double CalculateEnergyFluctuation(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var heatCapacity = system.Particles.Sum(p => p.HeatCapacity);
            
            // Energy fluctuation based on heat capacity
            return Math.Sqrt(_boltzmannConstant * temperature * temperature * heatCapacity);
        }

        private double CalculateParticleNumberFluctuation(LinguisticThermodynamicSystem system)
        {
            var particleCount = system.Particles.Count;
            
            // Simplified particle number fluctuation (Poisson-like)
            return Math.Sqrt(particleCount);
        }

        private double CalculateVolumeFluctuation(LinguisticThermodynamicSystem system)
        {
            var totalVolume = system.Particles.Sum(p => p.Volume);
            var particleCount = system.Particles.Count;
            
            // Simplified volume fluctuation
            return totalVolume * Math.Sqrt(1.0 / particleCount);
        }

        private ResponseFunctions CalculateResponseFunctions(LinguisticThermodynamicSystem system)
        {
            return new ResponseFunctions
            {
                Susceptibility = CalculateSusceptibility(system),
                Compressibility = system.SystemPressure / (system.SystemPressure + 1.0),
                HeatCapacity = system.Particles.Sum(p => p.HeatCapacity),
                ExpansionCoefficient = 1e-5
            };
        }

        private CorrelationFunctions CalculateCorrelationFunctions(LinguisticThermodynamicSystem system)
        {
            return new CorrelationFunctions
            {
                TimeCorrelationFunction = CalculateTimeCorrelationFunction(system),
                SpaceCorrelationFunction = CalculateSpaceCorrelationFunction(system),
                SpacetimeCorrelationFunction = CalculateSpacetimeCorrelationFunction(system),
                CorrelationLength = CalculateCorrelationLength(system),
                CorrelationTime = CalculateCorrelationTime(system)
            };
        }

        private double CalculateSusceptibility(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var heatCapacity = system.Particles.Sum(p => p.HeatCapacity);
            return heatCapacity / (_boltzmannConstant * temperature * temperature);
        }

        private double[] CalculatePressureGradient(LinguisticThermodynamicSystem system)
        {
            var pressures = system.Particles.Select(p => p.Pressure).ToArray();
            var gradient = new double[pressures.Length];
            
            for (int i = 1; i < pressures.Length - 1; i++)
            {
                gradient[i] = (pressures[i+1] - pressures[i-1]) / 2.0;
            }
            
            gradient[0] = pressures[1] - pressures[0];
            gradient[pressures.Length - 1] = pressures[pressures.Length - 1] - pressures[pressures.Length - 2];
            
            return gradient;
        }

        private double CalculateThermalBoundaryLayer(LinguisticThermodynamicSystem system)
        {
            var thermalDiffusivity = CalculateThermalDiffusivity(system);
            var characteristicVelocity = system.Particles.Average(p => p.Velocity);
            return Math.Sqrt(thermalDiffusivity / characteristicVelocity);
        }

        private List<HotSpot> FindHotSpots(LinguisticThermodynamicSystem system)
        {
            var averageTemperature = system.SystemTemperature;
            var threshold = averageTemperature * 1.2;
            
            return system.Particles.Where(p => p.Temperature > threshold)
                                .Select(p => new HotSpot
                                {
                                    Particle = p,
                                    Temperature = p.Temperature,
                                    Intensity = p.Temperature / averageTemperature,
                                    Location = p.Position
                                }).ToList();
        }

        private List<ColdSpot> FindColdSpots(LinguisticThermodynamicSystem system)
        {
            var averageTemperature = system.SystemTemperature;
            var threshold = averageTemperature * 0.8;
            
            return system.Particles.Where(p => p.Temperature < threshold)
                                .Select(p => new ColdSpot
                                {
                                    Particle = p,
                                    Temperature = p.Temperature,
                                    Intensity = averageTemperature / p.Temperature,
                                    Location = p.Position
                                }).ToList();
        }

        private List<ThermalWave> DetectThermalWaves(LinguisticThermodynamicSystem system)
        {
            var temperatures = system.Particles.Select(p => p.Temperature).ToArray();
            var waves = new List<ThermalWave>();
            
            // Simple wave detection based on temperature oscillations
            for (int i = 1; i < temperatures.Length - 1; i++)
            {
                if (temperatures[i] > temperatures[i-1] && temperatures[i] > temperatures[i+1])
                {
                    waves.Add(new ThermalWave
                    {
                        Position = i,
                        Amplitude = temperatures[i] - temperatures.Average(),
                        Wavelength = 2.0,
                        Frequency = 1.0,
                        Phase = 0.0,
                        Speed = CalculateThermalWaveSpeed(system)
                    });
                }
            }
            
            return waves;
        }

        private double CalculateTemperatureFluctuations(LinguisticThermodynamicSystem system)
        {
            var temperatures = system.Particles.Select(p => p.Temperature).ToList();
            var mean = temperatures.Average();
            return temperatures.Average(t => Math.Pow(t - mean, 2));
        }

        private List<PressureWave> DetectPressureWaves(LinguisticThermodynamicSystem system)
        {
            var pressures = system.Particles.Select(p => p.Pressure).ToArray();
            var waves = new List<PressureWave>();
            
            for (int i = 1; i < pressures.Length - 1; i++)
            {
                if (pressures[i] > pressures[i-1] && pressures[i] > pressures[i+1])
                {
                    waves.Add(new PressureWave
                    {
                        Position = i,
                        Amplitude = pressures[i] - pressures.Average(),
                        Wavelength = 2.0,
                        Frequency = CalculateSoundFrequency(system),
                        Speed = CalculateSoundSpeed(system)
                    });
                }
            }
            
            return waves;
        }

        private double CalculatePressureFluctuations(LinguisticThermodynamicSystem system)
        {
            var pressures = system.Particles.Select(p => p.Pressure).ToList();
            var mean = pressures.Average();
            return pressures.Average(p => Math.Pow(p - mean, 2));
        }

        private List<AcousticMode> CalculateAcousticModes(LinguisticThermodynamicSystem system)
        {
            var modes = new List<AcousticMode>();
            var systemSize = Math.Pow(system.SystemVolume, 1.0/3.0);
            var soundSpeed = CalculateSoundSpeed(system);
            
            for (int n = 1; n <= 3; n++)
            {
                modes.Add(new AcousticMode
                {
                    ModeNumber = n,
                    Frequency = n * soundSpeed / (2 * systemSize),
                    Wavelength = 2 * systemSize / n,
                    Amplitude = 1.0 / n,
                    Phase = 0.0
                });
            }
            
            return modes;
        }

        private List<ShockWave> DetectShockWaves(LinguisticThermodynamicSystem system)
        {
            var shockWaves = new List<ShockWave>();
            var velocities = system.Particles.Select(p => p.Velocity).ToList();
            var soundSpeed = CalculateSoundSpeed(system);
            
            for (int i = 0; i < velocities.Count; i++)
            {
                if (velocities[i] > soundSpeed)
                {
                    shockWaves.Add(new ShockWave
                    {
                        Position = i,
                        MachNumber = velocities[i] / soundSpeed,
                        PressureRatio = CalculateShockPressureRatio(velocities[i] / soundSpeed),
                        TemperatureRatio = CalculateShockTemperatureRatio(velocities[i] / soundSpeed),
                        DensityRatio = CalculateShockDensityRatio(velocities[i] / soundSpeed)
                    });
                }
            }
            
            return shockWaves;
        }

        private double CalculateBulkModulus(LinguisticThermodynamicSystem system)
        {
            return system.SystemPressure * 1.1; // Simplified
        }

        private double CalculateYoungModulus(LinguisticThermodynamicSystem system)
        {
            var bulkModulus = CalculateBulkModulus(system);
            var shearModulus = CalculateShearModulus(system);
            return 9 * bulkModulus * shearModulus / (3 * bulkModulus + shearModulus);
        }

        private double CalculateShearModulus(LinguisticThermodynamicSystem system)
        {
            return CalculateBulkModulus(system) * 0.4; // Typical ratio
        }

        private double CalculatePoissonRatio(LinguisticThermodynamicSystem system)
        {
            var youngModulus = CalculateYoungModulus(system);
            var shearModulus = CalculateShearModulus(system);
            return (youngModulus / (2 * shearModulus)) - 1;
        }

        private double CalculateVolumeFluctuations(LinguisticThermodynamicSystem system)
        {
            var volumes = system.Particles.Select(p => p.Volume).ToList();
            var mean = volumes.Average();
            return volumes.Average(v => Math.Pow(v - mean, 2));
        }

        private double[] CalculateEnergyGradient(LinguisticThermodynamicSystem system)
        {
            var energies = system.Particles.Select(p => p.InternalEnergy).ToArray();
            var gradient = new double[energies.Length];
            
            for (int i = 1; i < energies.Length - 1; i++)
            {
                gradient[i] = (energies[i+1] - energies[i-1]) / 2.0;
            }
            
            gradient[0] = energies[1] - energies[0];
            gradient[energies.Length - 1] = energies[energies.Length - 1] - energies[energies.Length - 2];
            
            return gradient;
        }

        private double[] CalculateEnergyFlow(LinguisticThermodynamicSystem system)
        {
            var energyGradient = CalculateEnergyGradient(system);
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            return energyGradient.Select(g => -thermalConductivity * g).ToArray();
        }

        private double CalculateEnergyProduction(LinguisticThermodynamicSystem system)
        {
            return system.Particles.Sum(p => p.InternalEnergy) * 0.01; // Simplified production rate
        }

        private double CalculateEnergyFluctuations(LinguisticThermodynamicSystem system)
        {
            var energies = system.Particles.Select(p => p.InternalEnergy).ToList();
            var mean = energies.Average();
            return energies.Average(e => Math.Pow(e - mean, 2));
        }

        private double CalculateReactionQuotient(LinguisticThermodynamicSystem system)
        {
            // Simplified reaction quotient
            return system.Particles.Average(p => p.GibbsFreeEnergy) / (_boltzmannConstant * system.SystemTemperature);
        }

        private double CalculateFluctuationDissipation(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var frequency = 1.0; // Simplified
            return _boltzmannConstant * temperature / frequency;
        }

        private double[] CalculateChemicalPotentialGradient(LinguisticThermodynamicSystem system)
        {
            var chemicalPotentials = system.Particles.Select(p => p.ChemicalPotential).ToArray();
            var gradient = new double[chemicalPotentials.Length];
            
            for (int i = 1; i < chemicalPotentials.Length - 1; i++)
            {
                gradient[i] = (chemicalPotentials[i+1] - chemicalPotentials[i-1]) / 2.0;
            }
            
            gradient[0] = chemicalPotentials[1] - chemicalPotentials[0];
            gradient[chemicalPotentials.Length - 1] = chemicalPotentials[chemicalPotentials.Length - 1] - chemicalPotentials[chemicalPotentials.Length - 2];
            
            return gradient;
        }

        private double CalculateDiffusionCoefficient(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            var viscosity = 1e-3; // Simplified viscosity
            var particleRadius = 1e-9; // Simplified radius
            return _boltzmannConstant * temperature / (6 * Math.PI * viscosity * particleRadius);
        }

        private double CalculateFugacity(LinguisticThermodynamicSystem system)
        {
            var pressure = system.SystemPressure;
            var fugacityCoefficient = 0.95; // Simplified
            return pressure * fugacityCoefficient;
        }

        private double CalculateActivity(LinguisticThermodynamicSystem system)
        {
            var concentration = 1.0; // Simplified concentration
            var activityCoefficient = 0.9; // Simplified
            return concentration * activityCoefficient;
        }

        private double CalculateStandardChemicalPotential(LinguisticThermodynamicSystem system)
        {
            return system.Particles.Average(p => p.ChemicalPotential) * 0.8; // Simplified
        }

        private double CalculateIsothermalWork(LinguisticThermodynamicSystem system)
        {
            var pressure = system.SystemPressure;
            var volume = system.SystemVolume;
            return pressure * volume * Math.Log(2); // Expansion to double volume
        }

        private double CalculateIsothermalHeat(LinguisticThermodynamicSystem system)
        {
            return CalculateIsothermalWork(system); // ΔU = 0 for isothermal process
        }

        private double CalculateAdiabaticWork(LinguisticThermodynamicSystem system)
        {
            var gamma = 1.4; // Heat capacity ratio
            var pressure = system.SystemPressure;
            var volume = system.SystemVolume;
            return pressure * volume * (Math.Pow(2, 1 - gamma) - 1) / (1 - gamma);
        }

        private double CalculateAdiabaticInternalEnergyChange(LinguisticThermodynamicSystem system)
        {
            return -CalculateAdiabaticWork(system); // Q = 0 for adiabatic process
        }

        private double CalculateIsobaricWork(LinguisticThermodynamicSystem system)
        {
            var pressure = system.SystemPressure;
            var volume = system.SystemVolume;
            return pressure * volume * 0.2; // 20% volume increase
        }

        private double CalculateIsobaricHeat(LinguisticThermodynamicSystem system)
        {
            var heatCapacity = system.Particles.Sum(p => p.HeatCapacity);
            var temperatureChange = system.SystemTemperature * 0.2;
            return heatCapacity * temperatureChange;
        }

        private double CalculateIsobaricInternalEnergyChange(LinguisticThermodynamicSystem system)
        {
            return CalculateIsobaricHeat(system) - CalculateIsobaricWork(system);
        }

        private double CalculateHeatCapacityTemperatureDependence(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            return 1.0 + 0.001 * temperature; // Linear temperature dependence
        }

        private double CalculateDebyeTemperature(LinguisticThermodynamicSystem system)
        {
            return 300.0; // Simplified Debye temperature
        }

        private double CalculateEinsteinTemperature(LinguisticThermodynamicSystem system)
        {
            return 200.0; // Simplified Einstein temperature
        }

        private double CalculateThermalDiffusivity(LinguisticThermodynamicSystem system)
        {
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            var density = system.SystemMass / system.SystemVolume;
            var heatCapacity = system.Particles.Sum(p => p.HeatCapacity);
            return thermalConductivity / (density * heatCapacity);
        }

        private double CalculateThermalResistance(LinguisticThermodynamicSystem system)
        {
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            var thickness = Math.Pow(system.SystemVolume, 1.0/3.0);
            var area = Math.Pow(system.SystemVolume, 2.0/3.0);
            return thickness / (thermalConductivity * area);
        }

        private double CalculateConvectionHeatTransferCoefficient(LinguisticThermodynamicSystem system)
        {
            var thermalConductivity = CalculateSystemThermalConductivity(system);
            var characteristicLength = Math.Pow(system.SystemVolume, 1.0/3.0);
            var nusseltNumber = CalculateNusseltNumber(system);
            return nusseltNumber * thermalConductivity / characteristicLength;
        }

        private double CalculateBoundaryLayerThickness(LinguisticThermodynamicSystem system)
        {
            var kinematicViscosity = 1e-6;
            var characteristicVelocity = system.Particles.Average(p => p.Velocity);
            var characteristicLength = Math.Pow(system.SystemVolume, 1.0/3.0);
            var reynoldsNumber = characteristicVelocity * characteristicLength / kinematicViscosity;
            return 5.0 * characteristicLength / Math.Sqrt(reynoldsNumber);
        }

        private double CalculateThermalWaveSpeed(LinguisticThermodynamicSystem system)
        {
            var thermalDiffusivity = CalculateThermalDiffusivity(system);
            var frequency = 1.0; // Simplified frequency
            return Math.Sqrt(2 * thermalDiffusivity * frequency);
        }

        private double CalculateSoundFrequency(LinguisticThermodynamicSystem system)
        {
            var soundSpeed = CalculateSoundSpeed(system);
            var wavelength = 1.0; // Simplified wavelength
            return soundSpeed / wavelength;
        }

        private double CalculateSoundSpeed(LinguisticThermodynamicSystem system)
        {
            var gamma = 1.4; // Heat capacity ratio
            var pressure = system.SystemPressure;
            var density = system.SystemMass / system.SystemVolume;
            return Math.Sqrt(gamma * pressure / density);
        }

        private double CalculateShockPressureRatio(double machNumber)
        {
            var gamma = 1.4;
            return 1 + 2 * gamma / (gamma + 1) * (machNumber * machNumber - 1);
        }

        private double CalculateShockTemperatureRatio(double machNumber)
        {
            var gamma = 1.4;
            var pressureRatio = CalculateShockPressureRatio(machNumber);
            return pressureRatio * ((2 + (gamma - 1) * machNumber * machNumber) / ((gamma + 1) * machNumber * machNumber));
        }

        private double CalculateShockDensityRatio(double machNumber)
        {
            var gamma = 1.4;
            return ((gamma + 1) * machNumber * machNumber) / ((gamma - 1) * machNumber * machNumber + 2);
        }

        private double CalculateExpansionTemperatureDependence(LinguisticThermodynamicSystem system)
        {
            var temperature = system.SystemTemperature;
            return 1e-5 * (1 + 0.001 * temperature); // Linear temperature dependence
        }

        private double CalculateThermalStrain(LinguisticThermodynamicSystem system)
        {
            var expansionCoefficient = 1e-5;
            var temperatureChange = system.SystemTemperature - 300.0; // Reference temperature
            return expansionCoefficient * temperatureChange;
        }

        private double CalculateThermalStress(LinguisticThermodynamicSystem system)
        {
            var youngModulus = CalculateYoungModulus(system);
            var thermalStrain = CalculateThermalStrain(system);
            var poissonRatio = CalculatePoissonRatio(system);
            return youngModulus * thermalStrain / (1 - poissonRatio);
        }

        private double CalculateTimeCorrelationFunction(LinguisticThermodynamicSystem system)
        {
            var relaxationTime = CalculateRelaxationTime(system);
            return Math.Exp(-1.0 / relaxationTime); // Simplified exponential decay
        }

        private double CalculateSpaceCorrelationFunction(LinguisticThermodynamicSystem system)
        {
            var correlationLength = CalculateCorrelationLength(system);
            return Math.Exp(-1.0 / correlationLength); // Simplified exponential decay
        }

        private double CalculateSpacetimeCorrelationFunction(LinguisticThermodynamicSystem system)
        {
            var timeCorrelation = CalculateTimeCorrelationFunction(system);
            var spaceCorrelation = CalculateSpaceCorrelationFunction(system);
            return timeCorrelation * spaceCorrelation;
        }

        private double CalculateCorrelationLength(LinguisticThermodynamicSystem system)
        {
            var meanFreePath = system.Particles.Average(p => p.MeanFreePath);
            return meanFreePath * 10; // Simplified correlation length
        }

        private double CalculateCorrelationTime(LinguisticThermodynamicSystem system)
        {
            var collisionFrequency = system.Particles.Average(p => p.CollisionFrequency);
            return 1.0 / collisionFrequency;
        }

    }

    /// <summary>
    /// نتيجة المعالجة الحرارية
    /// </summary>
    public class ThermodynamicsResult
    {
        public string OriginalText { get; set; }
        public LinguisticThermodynamicSystem LinguisticSystem { get; set; }
        public SystemEntropy SystemEntropy { get; set; }
        public SystemEnthalpy SystemEnthalpy { get; set; }
        public ThermalEquilibrium ThermalEquilibrium { get; set; }
        public HeatFlowSimulation HeatFlow { get; set; }
        public TemperatureDistribution TemperatureDistribution { get; set; }
        public PressureDistribution PressureDistribution { get; set; }
        public VolumeDistribution VolumeDistribution { get; set; }
        public InternalEnergy InternalEnergy { get; set; }
        public GibbsFreeEnergy GibbsFreeEnergy { get; set; }
        public HelmholtzFreeEnergy HelmholtzFreeEnergy { get; set; }
        public ChemicalPotential ChemicalPotential { get; set; }
        public List<PhaseTransition> PhaseTransitions { get; set; }
        public List<ThermodynamicProcess> ThermodynamicProcesses { get; set; }
        public HeatCapacity HeatCapacity { get; set; }
        public Compressibility Compressibility { get; set; }
        public ThermalExpansion ThermalExpansion { get; set; }
    }

    // أنواع البيانات المساعدة للديناميكا الحرارية

    public class LinguisticThermodynamicSystem
    {
        public List<LinguisticThermodynamicParticle> Particles { get; set; }
        public double SystemTemperature { get; set; }
        public double SystemPressure { get; set; }
        public double SystemVolume { get; set; }
        public int NumberOfParticles { get; set; }
        public double SystemMass { get; set; }
        public double SystemEnergy { get; set; }
        public double SystemMomentum { get; set; }
        public double SystemAngularMomentum { get; set; }
        public List<Microstate> Microstates { get; set; }
        public List<Macrostate> Macrostates { get; set; }
        public double PartitionFunction { get; set; }
        public DensityOfStates DensityOfStates { get; set; }
        public PhaseSpace PhaseSpace { get; set; }
    }

    public class LinguisticThermodynamicParticle
    {
        public string Word { get; set; }
        public int Position { get; set; }
        public double Mass { get; set; }
        public double Velocity { get; set; }
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public double Volume { get; set; }
        public double InternalEnergy { get; set; }
        public double KineticEnergy { get; set; }
        public double PotentialEnergy { get; set; }
        public double Entropy { get; set; }
        public double Enthalpy { get; set; }
        public double GibbsFreeEnergy { get; set; }
        public double ChemicalPotential { get; set; }
        public double HeatCapacity { get; set; }
        public int DegreesOfFreedom { get; set; }
        public List<QuantumThermodynamicState> QuantumStates { get; set; }
        public double ThermalWavelength { get; set; }
        public double MeanFreePath { get; set; }
        public double CollisionFrequency { get; set; }
        public double ThermalConductivity { get; set; }
        public double SpecificHeat { get; set; }
    }

    public class QuantumThermodynamicState
    {
        public int PrincipalQuantumNumber { get; set; }
        public double Energy { get; set; }
        public int Degeneracy { get; set; }
        public double OccupancyProbability { get; set; }
    }

    public class Microstate
    {
        public int Index { get; set; }
        public double Energy { get; set; }
        public double Probability { get; set; }
        public int Degeneracy { get; set; }
    }

    public class Macrostate
    {
        public int EnergyLevel { get; set; }
        public int ParticleCount { get; set; }
        public double TotalEnergy { get; set; }
        public double Temperature { get; set; }
        public double Entropy { get; set; }
        public int MicrostateCount { get; set; }
    }

    public class DensityOfStates
    {
        public double[] EnergyValues { get; set; }
        public double[] Density { get; set; }
        public int TotalStates { get; set; }
        public double AverageEnergy { get; set; }
        public double EnergySpread { get; set; }
    }

    public class PhaseSpace
    {
        public List<double> Positions { get; set; }
        public List<double> Momenta { get; set; }
        public double PhaseSpaceVolume { get; set; }
        public bool LiouvilleTheorem { get; set; }
        public bool Ergodicity { get; set; }
        public bool Mixing { get; set; }
        public double RecurrenceTime { get; set; }
    }

    public class SystemEntropy
    {
        public double TotalEntropy { get; set; }
        public double ConfigurationalEntropy { get; set; }
        public double ThermalEntropy { get; set; }
        public double MixingEntropy { get; set; }
        public double QuantumEntropy { get; set; }
        public double InformationEntropy { get; set; }
        public double EntropyDensity { get; set; }
        public double EntropyProduction { get; set; }
        public double EntropyFlow { get; set; }
        public double EntropyGradient { get; set; }
        public double MaxEntropy { get; set; }
        public double RelativeEntropy { get; set; }
        public double MutualInformation { get; set; }
        public double EntanglementEntropy { get; set; }
    }

    public class SystemEnthalpy
    {
        public double TotalEnthalpy { get; set; }
        public double InternalEnergyComponent { get; set; }
        public double PressureVolumeWork { get; set; }
        public double EnthalpyDensity { get; set; }
        public double EnthalpyFlow { get; set; }
        public double EnthalpyGradient { get; set; }
        public double EnthalpyProduction { get; set; }
        public double SpecificEnthalpy { get; set; }
        public double MolarEnthalpy { get; set; }
        public double FormationEnthalpy { get; set; }
        public double ReactionEnthalpy { get; set; }
        public double PhaseTransitionEnthalpy { get; set; }
    }

    public class ThermalEquilibrium
    {
        public double EquilibriumTemperature { get; set; }
        public double EquilibriumPressure { get; set; }
        public double EquilibriumVolume { get; set; }
        public bool ChemicalEquilibrium { get; set; }
        public bool MechanicalEquilibrium { get; set; }
        public bool IsThermalEquilibrium { get; set; }
        public EquilibriumType EquilibriumType { get; set; }
        public EquilibriumStability Stability { get; set; }
        public double RelaxationTime { get; set; }
        public ApproachToEquilibrium ApproachToEquilibrium { get; set; }
        public EquilibriumFluctuations Fluctuations { get; set; }
        public ResponseFunctions ResponseFunctions { get; set; }
        public CorrelationFunctions CorrelationFunctions { get; set; }
        public double Susceptibility { get; set; }
    }

    public class ApproachToEquilibrium
    {
        public double RelaxationTime { get; set; }
        public bool ExponentialDecay { get; set; }
        public double TimeConstant { get; set; }
        public double AsymptoticValue { get; set; }
        public double InitialDeviation { get; set; }
        public double CurrentDeviation { get; set; }
    }

    public class EquilibriumFluctuations
    {
        public double TemperatureFluctuation { get; set; }
        public double PressureFluctuation { get; set; }
        public double EnergyFluctuation { get; set; }
        public double ParticleNumberFluctuation { get; set; }
        public double VolumeFluctuation { get; set; }
    }

    public class ResponseFunctions
    {
        public double Susceptibility { get; set; }
        public double Compressibility { get; set; }
        public double HeatCapacity { get; set; }
        public double ExpansionCoefficient { get; set; }
    }

    public class CorrelationFunctions
    {
        public double TimeCorrelationFunction { get; set; }
        public double SpaceCorrelationFunction { get; set; }
        public double SpacetimeCorrelationFunction { get; set; }
        public double CorrelationLength { get; set; }
        public double CorrelationTime { get; set; }
    }

    public class HeatFlowSimulation
    {
        public double[] TemperatureGradient { get; set; }
        public double[] HeatFlux { get; set; }
        public double ThermalConductivity { get; set; }
        public Convection Convection { get; set; }
        public Radiation Radiation { get; set; }
        public Conduction Conduction { get; set; }
        public double HeatTransferCoefficient { get; set; }
        public double NusseltNumber { get; set; }
        public double PrandtlNumber { get; set; }
        public double ReynoldsNumber { get; set; }
        public double BiotNumber { get; set; }
        public double FourierNumber { get; set; }
        public double PecletNumber { get; set; }
        public double StantonNumber { get; set; }
    }

    public class Convection
    {
        public double RayleighNumber { get; set; }
        public double NusseltNumber { get; set; }
        public ConvectionType ConvectionType { get; set; }
        public double HeatTransferCoefficient { get; set; }
        public double BoundaryLayerThickness { get; set; }
    }

    public class Radiation
    {
        public double Temperature { get; set; }
        public double Emissivity { get; set; }
        public double RadiatedPower { get; set; }
        public double Wavelength { get; set; }
        public bool BlackbodyRadiation { get; set; }
        public double ViewFactor { get; set; }
    }

    public class Conduction
    {
        public double ThermalConductivity { get; set; }
        public double[] TemperatureGradient { get; set; }
        public double[] HeatFlux { get; set; }
        public bool FourierLaw { get; set; }
        public double ThermalResistance { get; set; }
        public double ThermalDiffusivity { get; set; }
    }

    public class TemperatureDistribution
    {
        public List<double> Temperatures { get; set; }
        public double AverageTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public double MinTemperature { get; set; }
        public double[] TemperatureGradient { get; set; }
        public double ThermalBoundaryLayer { get; set; }
        public List<HotSpot> HotSpots { get; set; }
        public List<ColdSpot> ColdSpots { get; set; }
        public List<ThermalWave> ThermalWaves { get; set; }
        public double TemperatureFluctuations { get; set; }
    }

    public class HotSpot
    {
        public LinguisticThermodynamicParticle Particle { get; set; }
        public double Temperature { get; set; }
        public double Intensity { get; set; }
        public int Location { get; set; }
    }

    public class ColdSpot
    {
        public LinguisticThermodynamicParticle Particle { get; set; }
        public double Temperature { get; set; }
        public double Intensity { get; set; }
        public int Location { get; set; }
    }

    public class ThermalWave
    {
        public int Position { get; set; }
        public double Amplitude { get; set; }
        public double Wavelength { get; set; }
        public double Frequency { get; set; }
        public double Phase { get; set; }
        public double Speed { get; set; }
    }

    public class PressureDistribution
    {
        public List<double> Pressures { get; set; }
        public double AveragePressure { get; set; }
        public double MaxPressure { get; set; }
        public double MinPressure { get; set; }
        public double[] PressureGradient { get; set; }
        public List<PressureWave> PressureWaves { get; set; }
        public double PressureFluctuations { get; set; }
        public List<AcousticMode> AcousticModes { get; set; }
        public List<ShockWave> ShockWaves { get; set; }
    }

    public class PressureWave
    {
        public int Position { get; set; }
        public double Amplitude { get; set; }
        public double Wavelength { get; set; }
        public double Frequency { get; set; }
        public double Speed { get; set; }
    }

    public class AcousticMode
    {
        public int ModeNumber { get; set; }
        public double Frequency { get; set; }
        public double Wavelength { get; set; }
        public double Amplitude { get; set; }
        public double Phase { get; set; }
    }

    public class ShockWave
    {
        public int Position { get; set; }
        public double MachNumber { get; set; }
        public double PressureRatio { get; set; }
        public double TemperatureRatio { get; set; }
        public double DensityRatio { get; set; }
    }

    public class VolumeDistribution
    {
        public List<double> Volumes { get; set; }
        public double TotalVolume { get; set; }
        public double AverageVolume { get; set; }
        public List<double> VolumeFraction { get; set; }
        public Compressibility Compressibility { get; set; }
        public double BulkModulus { get; set; }
        public double VolumeFluctuations { get; set; }
        public ThermalExpansion ExpansionCoefficient { get; set; }
    }

    public class InternalEnergy
    {
        public double TotalInternalEnergy { get; set; }
        public double KineticEnergy { get; set; }
        public double PotentialEnergy { get; set; }
        public double EnergyDensity { get; set; }
        public double[] EnergyGradient { get; set; }
        public double[] EnergyFlow { get; set; }
        public double EnergyProduction { get; set; }
        public double EnergyFluctuations { get; set; }
    }

    public class GibbsFreeEnergy
    {
        public double TotalGibbsFreeEnergy { get; set; }
        public double GibbsEnergyDensity { get; set; }
        public double ChemicalPotential { get; set; }
        public bool Spontaneity { get; set; }
        public double EquilibriumConstant { get; set; }
        public double ReactionQuotient { get; set; }
    }

    public class HelmholtzFreeEnergy
    {
        public double TotalHelmholtzFreeEnergy { get; set; }
        public double HelmholtzEnergyDensity { get; set; }
        public double WorkFunction { get; set; }
        public double PartitionFunction { get; set; }
        public bool CanonicalEnsemble { get; set; }
        public double FluctuationDissipation { get; set; }
    }

    public class ChemicalPotential
    {
        public double TotalChemicalPotential { get; set; }
        public double AverageChemicalPotential { get; set; }
        public double[] ChemicalPotentialGradient { get; set; }
        public double DiffusionCoefficient { get; set; }
        public double Fugacity { get; set; }
        public double Activity { get; set; }
        public double StandardChemicalPotential { get; set; }
    }

    public class PhaseTransition
    {
        public PhaseTransitionType Type { get; set; }
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public double LatentHeat { get; set; }
        public int TransitionOrder { get; set; }
        public bool CriticalPoint { get; set; }
    }

    public class ThermodynamicProcess
    {
        public ProcessType Type { get; set; }
        public double InitialTemperature { get; set; }
        public double FinalTemperature { get; set; }
        public double WorkDone { get; set; }
        public double HeatTransfer { get; set; }
        public double InternalEnergyChange { get; set; }
    }

    public class HeatCapacity
    {
        public double ConstantPressureHeatCapacity { get; set; }
        public double ConstantVolumeHeatCapacity { get; set; }
        public double HeatCapacityRatio { get; set; }
        public double SpecificHeatCapacity { get; set; }
        public double MolarHeatCapacity { get; set; }
        public double TemperatureDependence { get; set; }
        public double DebyeTemperature { get; set; }
        public double EinsteinTemperature { get; set; }
    }

    public class Compressibility
    {
        public double IsothermalCompressibility { get; set; }
        public double AdiabaticCompressibility { get; set; }
        public double BulkModulus { get; set; }
        public double YoungModulus { get; set; }
        public double ShearModulus { get; set; }
        public double PoissonRatio { get; set; }
    }

    public class ThermalExpansion
    {
        public double LinearExpansionCoefficient { get; set; }
        public double VolumetricExpansionCoefficient { get; set; }
        public double AreaExpansionCoefficient { get; set; }
        public double TemperatureDependence { get; set; }
        public double ThermalStrain { get; set; }
        public double ThermalStress { get; set; }
    }

    // أنواع التعدادات

    public enum EquilibriumType
    {
        None,
        Thermal,
        Mechanical,
        Chemical,
        Complete
    }

    public enum EquilibriumStability
    {
        Stable,
        Unstable,
        Metastable
    }

    public enum ConvectionType
    {
        Natural,
        Forced,
        Mixed
    }

    public enum PhaseTransitionType
    {
        Melting,
        Freezing,
        Vaporization,
        Condensation,
        Sublimation,
        Deposition,
        Ionization,
        Recombination
    }

    public enum ProcessType
    {
        Isothermal,
        Adiabatic,
        Isobaric,
        Isochoric,
        Polytropic,
        Irreversible
    }
}