using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AtomicLinguisticSystem.Core;

namespace AtomicLinguisticSystem.Modules
{
    /// <summary>
    /// محرك التفاعلات النووية اللغوية - محاكاة التفاعلات النووية في اللغة
    /// </summary>
    public class LinguisticNuclearInteractionsEngine
    {
        private readonly Dictionary<string, LinguisticNucleus> _nucleiDatabase;
        private readonly Dictionary<string, NuclearForce> _nuclearForces;
        private readonly Dictionary<string, NuclearReaction> _reactionTypes;
        private readonly QuantumModule _quantumModule;
        
        public LinguisticNuclearInteractionsEngine()
        {
            _nucleiDatabase = new Dictionary<string, LinguisticNucleus>();
            _nuclearForces = new Dictionary<string, NuclearForce>();
            _reactionTypes = new Dictionary<string, NuclearReaction>();
            _quantumModule = new QuantumModule();
            InitializeNuclearData();
        }
        
        /// <summary>
        /// تحليل التفاعلات النووية اللغوية
        /// </summary>
        public NuclearInteractionResult AnalyzeNuclearInteractions(string text)
        {
            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var nuclei = CreateLinguisticNuclei(words);
            var interactions = CalculateNuclearInteractions(nuclei);
            var reactions = CalculateNuclearReactions(nuclei, interactions);
            var bindingEnergy = CalculateBindingEnergy(nuclei);
            var decayProcesses = CalculateDecayProcesses(nuclei);
            var fusionEvents = CalculateFusionEvents(nuclei);
            var fissionEvents = CalculateFissionEvents(nuclei);
            
            return new NuclearInteractionResult
            {
                Text = text,
                Nuclei = nuclei,
                Interactions = interactions,
                Reactions = reactions,
                BindingEnergy = bindingEnergy,
                DecayProcesses = decayProcesses,
                FusionEvents = fusionEvents,
                FissionEvents = fissionEvents,
                NuclearStability = CalculateNuclearStability(nuclei),
                ChainReactions = CalculateChainReactions(reactions),
                EnergyRelease = CalculateTotalEnergyRelease(reactions),
                NuclearMass = CalculateNuclearMass(nuclei),
                HalfLife = CalculateHalfLife(nuclei),
                CrossSection = CalculateCrossSection(nuclei),
                NuclearPotential = CalculateNuclearPotential(nuclei)
            };
        }
        
        /// <summary>
        /// إنشاء نوى لغوية
        /// </summary>
        private List<LinguisticNucleus> CreateLinguisticNuclei(string[] words)
        {
            var nuclei = new List<LinguisticNucleus>();
            
            foreach (var word in words)
            {
                if (!_nucleiDatabase.ContainsKey(word))
                {
                    _nucleiDatabase[word] = CreateNucleusFromWord(word);
                }
                
                var nucleus = CloneNucleus(_nucleiDatabase[word]);
                nucleus.CurrentPosition = Array.IndexOf(words, word);
                nuclei.Add(nucleus);
            }
            
            return nuclei;
        }
        
        /// <summary>
        /// إنشاء نواة من كلمة
        /// </summary>
        private LinguisticNucleus CreateNucleusFromWord(string word)
        {
            var protons = CalculateProtonCount(word);
            var neutrons = CalculateNeutronCount(word);
            var massNumber = protons + neutrons;
            var nuclearCharge = CalculateNuclearCharge(protons);
            var nuclearRadius = CalculateNuclearRadius(massNumber);
            var bindingEnergy = CalculateInitialBindingEnergy(protons, neutrons);
            
            return new LinguisticNucleus
            {
                Word = word,
                ProtonCount = protons,
                NeutronCount = neutrons,
                MassNumber = massNumber,
                NuclearCharge = nuclearCharge,
                NuclearRadius = nuclearRadius,
                BindingEnergy = bindingEnergy,
                NuclearSpin = CalculateNuclearSpin(word),
                MagneticMoment = CalculateMagneticMoment(word),
                ExcitationEnergy = 0,
                IsStable = DetermineStability(protons, neutrons),
                DecayMode = DetermineDecayMode(protons, neutrons),
                HalfLife = CalculateInitialHalfLife(protons, neutrons),
                CrossSection = CalculateInitialCrossSection(word),
                NuclearPotential = CalculateInitialNuclearPotential(word)
            };
        }
        
        /// <summary>
        /// حساب التفاعلات النووية
        /// </summary>
        private List<NuclearInteraction> CalculateNuclearInteractions(List<LinguisticNucleus> nuclei)
        {
            var interactions = new List<NuclearInteraction>();
            
            for (int i = 0; i < nuclei.Count; i++)
            {
                for (int j = i + 1; j < nuclei.Count; j++)
                {
                    var nucleus1 = nuclei[i];
                    var nucleus2 = nuclei[j];
                    
                    var interaction = CalculateInteraction(nucleus1, nucleus2);
                    if (interaction.Strength > 0.1) // فقط التفاعلات القوية
                    {
                        interactions.Add(interaction);
                    }
                }
            }
            
            return interactions;
        }
        
        /// <summary>
        /// حساب التفاعل بين نواتين
        /// </summary>
        private NuclearInteraction CalculateInteraction(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            var distance = CalculateNuclearDistance(nucleus1, nucleus2);
            var coulombForce = CalculateCoulombForce(nucleus1, nucleus2, distance);
            var nuclearForce = CalculateStrongNuclearForce(nucleus1, nucleus2, distance);
            var weakForce = CalculateWeakNuclearForce(nucleus1, nucleus2, distance);
            
            var totalForce = coulombForce + nuclearForce + weakForce;
            var interactionEnergy = CalculateInteractionEnergy(nucleus1, nucleus2, distance);
            var tunnelingProbability = CalculateTunnelingProbability(nucleus1, nucleus2, interactionEnergy);
            
            return new NuclearInteraction
            {
                Nucleus1 = nucleus1,
                Nucleus2 = nucleus2,
                Distance = distance,
                CoulombForce = coulombForce,
                NuclearForce = nuclearForce,
                WeakForce = weakForce,
                TotalForce = totalForce,
                InteractionEnergy = interactionEnergy,
                TunnelingProbability = tunnelingProbability,
                InteractionType = DetermineInteractionType(totalForce, tunnelingProbability),
                Strength = Math.Abs(totalForce),
                CrossSection = CalculateInteractionCrossSection(nucleus1, nucleus2)
            };
        }
        
        /// <summary>
        /// Calculate nuclear reactions
        /// </summary>
        private List<NuclearReactionEvent> CalculateNuclearReactions(List<LinguisticNucleus> nuclei, List<NuclearInteraction> interactions)
        {
            var reactions = new List<NuclearReactionEvent>();
            
            foreach (var interaction in interactions)
            {
                if (interaction.TunnelingProbability > 0.5) // احتمال نفقي عالٍ
                {
                    var reaction = CalculateReaction(interaction);
                    if (reaction != null)
                    {
                        reactions.Add(reaction);
                    }
                }
            }
            
            return reactions;
        }
        
        /// <summary>
        /// Calculate a single nuclear reaction
        /// </summary>
        private NuclearReactionEvent CalculateReaction(NuclearInteraction interaction)
        {
            var reactionType = DetermineReactionType(interaction);
            var reactionEnergy = CalculateReactionEnergy(interaction, reactionType);
            var products = GenerateReactionProducts(interaction, reactionType);
            var qValue = CalculateQValue(interaction, products);
            
            return new NuclearReactionEvent
            {
                Interaction = interaction,
                ReactionType = reactionType,
                ReactionEnergy = reactionEnergy,
                Products = products,
                QValue = qValue,
                ThresholdEnergy = CalculateThresholdEnergy(interaction, reactionType),
                ReactionProbability = CalculateReactionProbability(interaction, reactionType),
                TimeScale = CalculateReactionTimeScale(interaction, reactionType),
                Byproducts = GenerateByproducts(products, reactionType)
            };
        }
        
        /// <summary>
        /// حساب طاقة الربط
        /// </summary>
        private NuclearBindingEnergy CalculateBindingEnergy(List<LinguisticNucleus> nuclei)
        {
            var totalBindingEnergy = 0.0;
            var bindingEnergyPerNucleon = new List<double>();
            var massDefect = 0.0;
            
            foreach (var nucleus in nuclei)
            {
                var bindingEnergy = nucleus.BindingEnergy;
                totalBindingEnergy += bindingEnergy;
                bindingEnergyPerNucleon.Add(bindingEnergy / nucleus.MassNumber);
                massDefect += CalculateMassDefect(nucleus);
            }
            
            return new NuclearBindingEnergy
            {
                TotalBindingEnergy = totalBindingEnergy,
                AverageBindingEnergyPerNucleon = bindingEnergyPerNucleon.Average(),
                MassDefect = massDefect,
                BindingEnergyCurve = GenerateBindingEnergyCurve(nuclei),
                MagicNumbers = IdentifyMagicNumbers(nuclei),
                ShellStructure = AnalyzeShellStructure(nuclei)
            };
        }
        
        /// <summary>
        /// Calculate decay processes
        /// </summary>
        private List<DecayProcess> CalculateDecayProcesses(List<LinguisticNucleus> nuclei)
        {
            var decayProcesses = new List<DecayProcess>();
            
            foreach (var nucleus in nuclei)
            {
                if (!nucleus.IsStable)
                {
                    var decay = CalculateDecay(nucleus);
                    if (decay != null)
                    {
                        decayProcesses.Add(decay);
                    }
                }
            }
            
            return decayProcesses;
        }
        
        /// <summary>
        /// Calculate decay of a single nucleus
        /// </summary>
        private DecayProcess CalculateDecay(LinguisticNucleus nucleus)
        {
            var decayMode = nucleus.DecayMode;
            var decayEnergy = CalculateDecayEnergy(nucleus, decayMode);
            var decayProducts = GenerateDecayProducts(nucleus, decayMode);
            var decayConstant = CalculateDecayConstant(nucleus);
            
            return new DecayProcess
            {
                ParentNucleus = nucleus,
                DecayMode = decayMode,
                DecayEnergy = decayEnergy,
                DecayProducts = decayProducts,
                DecayConstant = decayConstant,
                HalfLife = nucleus.HalfLife,
                MeanLifetime = CalculateMeanLifetime(decayConstant),
                BranchingRatio = CalculateBranchingRatio(nucleus, decayMode),
                DecayProbability = CalculateDecayProbability(nucleus, decayMode)
            };
        }
        
        /// <summary>
        /// Calculate fusion events
        /// </summary>
        private List<FusionEvent> CalculateFusionEvents(List<LinguisticNucleus> nuclei)
        {
            var fusionEvents = new List<FusionEvent>();
            
            for (int i = 0; i < nuclei.Count; i++)
            {
                for (int j = i + 1; j < nuclei.Count; j++)
                {
                    var nucleus1 = nuclei[i];
                    var nucleus2 = nuclei[j];
                    
                    if (CanFuse(nucleus1, nucleus2))
                    {
                        var fusion = CalculateFusion(nucleus1, nucleus2);
                        if (fusion != null)
                        {
                            fusionEvents.Add(fusion);
                        }
                    }
                }
            }
            
            return fusionEvents;
        }
        
        /// <summary>
        /// Calculate fusion of two nuclei
        /// </summary>
        private FusionEvent CalculateFusion(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            var fusionBarrier = CalculateFusionBarrier(nucleus1, nucleus2);
            var fusionEnergy = CalculateFusionEnergy(nucleus1, nucleus2);
            var fusedNucleus = CreateFusedNucleus(nucleus1, nucleus2);
            var energyReleased = fusionEnergy - fusionBarrier;
            
            return new FusionEvent
            {
                Reactant1 = nucleus1,
                Reactant2 = nucleus2,
                Product = fusedNucleus,
                FusionBarrier = fusionBarrier,
                FusionEnergy = fusionEnergy,
                EnergyReleased = energyReleased,
                FusionProbability = CalculateFusionProbability(nucleus1, nucleus2),
                CrossSection = CalculateFusionCrossSection(nucleus1, nucleus2),
                PlasmaConditions = CalculatePlasmaConditions(nucleus1, nucleus2)
            };
        }
        
        /// <summary>
        /// Calculate fission events
        /// </summary>
        private List<FissionEvent> CalculateFissionEvents(List<LinguisticNucleus> nuclei)
        {
            var fissionEvents = new List<FissionEvent>();
            
            foreach (var nucleus in nuclei)
            {
                if (CanFission(nucleus))
                {
                    var fission = CalculateFission(nucleus);
                    if (fission != null)
                    {
                        fissionEvents.Add(fission);
                    }
                }
            }
            
            return fissionEvents;
        }
        
        /// <summary>
        /// Calculate fission of a single nucleus
        /// </summary>
        private FissionEvent CalculateFission(LinguisticNucleus nucleus)
        {
            var fissionBarrier = CalculateFissionBarrier(nucleus);
            var fissionEnergy = CalculateFissionEnergy(nucleus);
            var fissionProducts = GenerateFissionProducts(nucleus);
            var neutronsReleased = CalculateNeutronsReleased(nucleus);
            
            return new FissionEvent
            {
                ParentNucleus = nucleus,
                FissionBarrier = fissionBarrier,
                FissionEnergy = fissionEnergy,
                FissionProducts = fissionProducts,
                NeutronsReleased = neutronsReleased,
                EnergyReleased = fissionEnergy - fissionBarrier,
                FissionProbability = CalculateFissionProbability(nucleus),
                CriticalMass = CalculateCriticalMass(nucleus),
                ChainReactionPotential = CalculateChainReactionPotential(nucleus, neutronsReleased)
            };
        }
        
        // الدوال المساعدة للحسابات النووية
        private int CalculateProtonCount(string word)
        {
            return Math.Max(1, word.Length / 2);
        }
        
        private int CalculateNeutronCount(string word)
        {
            return Math.Max(0, word.Length - CalculateProtonCount(word));
        }
        
        private double CalculateNuclearCharge(int protons)
        {
            return protons * 1.602e-19; // شحنة الإلكترون
        }
        
        private double CalculateNuclearRadius(int massNumber)
        {
            return 1.2e-15 * Math.Pow(massNumber, 1.0 / 3.0); // نصف قطر النواة بالمتر
        }
        
        private double CalculateInitialBindingEnergy(int protons, int neutrons)
        {
            var massNumber = protons + neutrons;
            return 15.75 * massNumber - 17.8 * Math.Pow(massNumber, 2.0 / 3.0) 
                   - 0.711 * Math.Pow(protons, 2) / Math.Pow(massNumber, 1.0 / 3.0)
                   - 23.7 * Math.Pow(neutrons - protons, 2) / massNumber; // صيغة شبه تجريبية
        }
        
        private double CalculateNuclearSpin(string word)
        {
            return (word.GetHashCode() % 10) / 2.0; // تبسيط
        }
        
        private double CalculateMagneticMoment(string word)
        {
            return (word.GetHashCode() % 100) / 10.0; // تبسيط
        }
        
        private bool DetermineStability(int protons, int neutrons)
        {
            var ratio = (double)neutrons / protons;
            return ratio >= 0.8 && ratio <= 1.5; // نطاق الاستقرار التقريبي
        }
        
        private DecayMode DetermineDecayMode(int protons, int neutrons)
        {
            var ratio = (double)neutrons / protons;
            if (ratio > 1.5) return DecayMode.BetaMinus;
            if (ratio < 0.8) return DecayMode.BetaPlus;
            if (protons > 82) return DecayMode.Alpha;
            return DecayMode.Stable;
        }
        
        private double CalculateInitialHalfLife(int protons, int neutrons)
        {
            var massNumber = protons + neutrons;
            return Math.Pow(10, massNumber / 10.0); // تبسيط
        }
        
        private double CalculateInitialCrossSection(string word)
        {
            return word.Length * 0.1; // تبسيط
        }
        
        private double CalculateInitialNuclearPotential(string word)
        {
            return -50.0 * word.Length; // بئر الجاذبية النووي
        }
        
        private LinguisticNucleus CloneNucleus(LinguisticNucleus original)
        {
            return new LinguisticNucleus
            {
                Word = original.Word,
                ProtonCount = original.ProtonCount,
                NeutronCount = original.NeutronCount,
                MassNumber = original.MassNumber,
                NuclearCharge = original.NuclearCharge,
                NuclearRadius = original.NuclearRadius,
                BindingEnergy = original.BindingEnergy,
                NuclearSpin = original.NuclearSpin,
                MagneticMoment = original.MagneticMoment,
                ExcitationEnergy = original.ExcitationEnergy,
                IsStable = original.IsStable,
                DecayMode = original.DecayMode,
                HalfLife = original.HalfLife,
                CrossSection = original.CrossSection,
                NuclearPotential = original.NuclearPotential
            };
        }
        
        private double CalculateNuclearDistance(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return Math.Abs(nucleus1.CurrentPosition - nucleus2.CurrentPosition) * 1e-10; // المسافة بالمتر
        }
        
        private double CalculateCoulombForce(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2, double distance)
        {
            var k = 8.99e9; // ثابت كولوم
            return k * nucleus1.NuclearCharge * nucleus2.NuclearCharge / (distance * distance);
        }
        
        private double CalculateStrongNuclearForce(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2, double distance)
        {
            var range = 1e-15; // مدى القوة النووية القوية
            if (distance > range * 10) return 0;
            
            return -1000 * Math.Exp(-distance / range); // قوة جذب قوية قصيرة المدى
        }
        
        private double CalculateWeakNuclearForce(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2, double distance)
        {
            return 0.001 * Math.Exp(-distance / 1e-18); // قوة ضعيفة جداً قصيرة المدى
        }
        
        private double CalculateInteractionEnergy(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2, double distance)
        {
            return (nucleus1.BindingEnergy + nucleus2.BindingEnergy) / distance * 1e-10;
        }
        
        private double CalculateTunnelingProbability(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2, double energy)
        {
            var barrier = CalculateCoulombBarrier(nucleus1, nucleus2);
            if (energy >= barrier) return 1.0;
            
            return Math.Exp(-2 * Math.Sqrt(2 * barrier * Math.Abs(barrier - energy)) / 1.054e-34); // معامل وينر
        }
        
        private double CalculateCoulombBarrier(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            var k = 8.99e9;
            var distance = nucleus1.NuclearRadius + nucleus2.NuclearRadius;
            return k * nucleus1.NuclearCharge * nucleus2.NuclearCharge / distance;
        }
        
        private InteractionType DetermineInteractionType(double force, double tunnelingProbability)
        {
            if (tunnelingProbability > 0.8) return InteractionType.Fusion;
            if (Math.Abs(force) > 1000) return InteractionType.Strong;
            if (Math.Abs(force) > 100) return InteractionType.Electromagnetic;
            return InteractionType.Weak;
        }
        
        private double CalculateInteractionCrossSection(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return Math.PI * Math.Pow(nucleus1.NuclearRadius + nucleus2.NuclearRadius, 2);
        }
        
        // دوال مساعدة إضافية (تبسيط)
        private ReactionType DetermineReactionType(NuclearInteraction interaction)
        {
            if (interaction.TunnelingProbability > 0.8) return ReactionType.Fusion;
            if (interaction.TotalForce < -1000) return ReactionType.Capture;
            return ReactionType.Scattering;
        }
        
        private double CalculateReactionEnergy(NuclearInteraction interaction, ReactionType type)
        {
            return Math.Abs(interaction.InteractionEnergy) * (type == ReactionType.Fusion ? 1.5 : 1.0);
        }
        
        private List<LinguisticNucleus> GenerateReactionProducts(NuclearInteraction interaction, ReactionType type)
        {
            var products = new List<LinguisticNucleus>();
            if (type == ReactionType.Fusion)
            {
                var fused = CreateFusedNucleus(interaction.Nucleus1, interaction.Nucleus2);
                products.Add(fused);
            }
            return products;
        }
        
        private double CalculateQValue(NuclearInteraction interaction, List<LinguisticNucleus> products)
        {
            var initialMass = interaction.Nucleus1.MassNumber + interaction.Nucleus2.MassNumber;
            var finalMass = products.Sum(p => p.MassNumber);
            return (initialMass - finalMass) * 931.5; // MeV
        }
        
        private double CalculateThresholdEnergy(NuclearInteraction interaction, ReactionType type)
        {
            return interaction.InteractionEnergy * 0.8;
        }
        
        private double CalculateReactionProbability(NuclearInteraction interaction, ReactionType type)
        {
            return interaction.TunnelingProbability * (type == ReactionType.Fusion ? 0.9 : 0.5);
        }
        
        private double CalculateReactionTimeScale(NuclearInteraction interaction, ReactionType type)
        {
            return 1e-23 / interaction.TunnelingProbability; // ثوانٍ
        }
        
        private List<string> GenerateByproducts(List<LinguisticNucleus> products, ReactionType type)
        {
            return type == ReactionType.Fusion ? new List<string> { "gamma_ray", "neutrino" } : new List<string>();
        }
        
        private double CalculateMassDefect(LinguisticNucleus nucleus)
        {
            return nucleus.BindingEnergy / 931.5; // تحويل الطاقة إلى كتلة
        }
        
        private List<double> GenerateBindingEnergyCurve(List<LinguisticNucleus> nuclei)
        {
            return nuclei.Select(n => n.BindingEnergy / n.MassNumber).ToList();
        }
        
        private List<int> IdentifyMagicNumbers(List<LinguisticNucleus> nuclei)
        {
            return new List<int> { 2, 8, 20, 28, 50, 82, 126 }; // أرقام سحرية نووية
        }
        
        private ShellStructure AnalyzeShellStructure(List<LinguisticNucleus> nuclei)
        {
            return new ShellStructure { ShellLevels = new List<string> { "1s", "1p", "1d", "2s" } };
        }
        
        private double CalculateDecayEnergy(LinguisticNucleus nucleus, DecayMode mode)
        {
            return nucleus.BindingEnergy * 0.1; // تبسيط
        }
        
        private List<DecayProduct> GenerateDecayProducts(LinguisticNucleus nucleus, DecayMode mode)
        {
            return new List<DecayProduct> { new DecayProduct { Type = "alpha", Energy = 5.0 } };
        }
        
        private double CalculateDecayConstant(LinguisticNucleus nucleus)
        {
            return Math.Log(2) / nucleus.HalfLife;
        }
        
        private double CalculateMeanLifetime(double decayConstant)
        {
            return 1.0 / decayConstant;
        }
        
        private double CalculateBranchingRatio(LinguisticNucleus nucleus, DecayMode mode)
        {
            return 0.8; // تبسيط
        }
        
        private double CalculateDecayProbability(LinguisticNucleus nucleus, DecayMode mode)
        {
            return 0.1; // تبسيط
        }
        
        private bool CanFuse(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return nucleus1.MassNumber + nucleus2.MassNumber < 56; // حتى الحديد
        }
        
        private LinguisticNucleus CreateFusedNucleus(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return new LinguisticNucleus
            {
                Word = nucleus1.Word + "_" + nucleus2.Word,
                ProtonCount = nucleus1.ProtonCount + nucleus2.ProtonCount,
                NeutronCount = nucleus1.NeutronCount + nucleus2.NeutronCount,
                MassNumber = nucleus1.MassNumber + nucleus2.MassNumber,
                NuclearCharge = nucleus1.NuclearCharge + nucleus2.NuclearCharge,
                NuclearRadius = CalculateNuclearRadius(nucleus1.MassNumber + nucleus2.MassNumber),
                BindingEnergy = nucleus1.BindingEnergy + nucleus2.BindingEnergy + 10,
                IsStable = true
            };
        }
        
        private double CalculateFusionBarrier(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return CalculateCoulombBarrier(nucleus1, nucleus2);
        }
        
        private double CalculateFusionEnergy(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return (nucleus1.BindingEnergy + nucleus2.BindingEnergy) * 1.1;
        }
        
        private double CalculateFusionProbability(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return 0.01; // تبسيط
        }
        
        private double CalculateFusionCrossSection(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return Math.PI * Math.Pow(nucleus1.NuclearRadius + nucleus2.NuclearRadius, 2) * 0.001;
        }
        
        private PlasmaConditions CalculatePlasmaConditions(LinguisticNucleus nucleus1, LinguisticNucleus nucleus2)
        {
            return new PlasmaConditions { Temperature = 1e8, Density = 1e20 }; // K و m^-3
        }
        
        private bool CanFission(LinguisticNucleus nucleus)
        {
            return nucleus.MassNumber > 56; // أثقل من الحديد
        }
        
        private double CalculateFissionBarrier(LinguisticNucleus nucleus)
        {
            return nucleus.BindingEnergy * 0.1;
        }
        
        private double CalculateFissionEnergy(LinguisticNucleus nucleus)
        {
            return nucleus.BindingEnergy * 0.8;
        }
        
        private List<FissionProduct> GenerateFissionProducts(LinguisticNucleus nucleus)
        {
            return new List<FissionProduct> 
            { 
                new FissionProduct { MassNumber = nucleus.MassNumber / 2 },
                new FissionProduct { MassNumber = nucleus.MassNumber / 2 }
            };
        }
        
        private int CalculateNeutronsReleased(LinguisticNucleus nucleus)
        {
            return 2 + (nucleus.MassNumber % 3); // 2-4 نيوترونات
        }
        
        private double CalculateFissionProbability(LinguisticNucleus nucleus)
        {
            return 0.05; // تبسيط
        }
        
        private double CalculateCriticalMass(LinguisticNucleus nucleus)
        {
            return nucleus.MassNumber * 1.67e-27 * 50; // كجم
        }
        
        private double CalculateChainReactionPotential(LinguisticNucleus nucleus, int neutrons)
        {
            return neutrons > 2 ? 1.5 : 0.8;
        }
        
        // دوال الحسابات النهائية
        private double CalculateNuclearStability(List<LinguisticNucleus> nuclei)
        {
            var stableNuclei = nuclei.Count(n => n.IsStable);
            return (double)stableNuclei / nuclei.Count;
        }
        
        private List<ChainReaction> CalculateChainReactions(List<NuclearReactionEvent> reactions)
        {
            return new List<ChainReaction>(); // تبسيط
        }
        
        private double CalculateTotalEnergyRelease(List<NuclearReactionEvent> reactions)
        {
            return reactions.Sum(r => r.QValue);
        }
        
        private double CalculateNuclearMass(List<LinguisticNucleus> nuclei)
        {
            return nuclei.Sum(n => n.MassNumber * 1.67e-27); // كجم
        }
        
        private double CalculateHalfLife(List<LinguisticNucleus> nuclei)
        {
            return nuclei.Average(n => n.HalfLife);
        }
        
        private double CalculateCrossSection(List<LinguisticNucleus> nuclei)
        {
            return nuclei.Average(n => n.CrossSection);
        }
        
        private double CalculateNuclearPotential(List<LinguisticNucleus> nuclei)
        {
            return nuclei.Average(n => n.NuclearPotential);
        }
        
        /// <summary>
        /// تهيئة البيانات النووية
        /// </summary>
        private void InitializeNuclearData()
        {
            _nuclearForces["strong"] = new NuclearForce { Type = "Strong", Range = 1e-15, Strength = 1000 };
            _nuclearForces["electromagnetic"] = new NuclearForce { Type = "Electromagnetic", Range = 1e-10, Strength = 100 };
            _nuclearForces["weak"] = new NuclearForce { Type = "Weak", Range = 1e-18, Strength = 0.001 };
            
            _reactionTypes["fusion"] = new NuclearReaction { Type = "Fusion", EnergyRelease = 100, Threshold = 10 };
            _reactionTypes["fission"] = new NuclearReaction { Type = "Fission", EnergyRelease = 200, Threshold = 5 };
            _reactionTypes["decay"] = new NuclearReaction { Type = "Decay", EnergyRelease = 5, Threshold = 0 };
        }
    }
    
    // فئات البيانات والنتائج
    public class NuclearInteractionResult
    {
        public string Text { get; set; }
        public List<LinguisticNucleus> Nuclei { get; set; }
        public List<NuclearInteraction> Interactions { get; set; }
        public List<NuclearReactionEvent> Reactions { get; set; }
        public NuclearBindingEnergy BindingEnergy { get; set; }
        public List<DecayProcess> DecayProcesses { get; set; }
        public List<FusionEvent> FusionEvents { get; set; }
        public List<FissionEvent> FissionEvents { get; set; }
        public double NuclearStability { get; set; }
        public List<ChainReaction> ChainReactions { get; set; }
        public double EnergyRelease { get; set; }
        public double NuclearMass { get; set; }
        public double HalfLife { get; set; }
        public double CrossSection { get; set; }
        public double NuclearPotential { get; set; }
    }
    
    public class LinguisticNucleus
    {
        public string Word { get; set; }
        public int ProtonCount { get; set; }
        public int NeutronCount { get; set; }
        public int MassNumber { get; set; }
        public double NuclearCharge { get; set; }
        public double NuclearRadius { get; set; }
        public double BindingEnergy { get; set; }
        public double NuclearSpin { get; set; }
        public double MagneticMoment { get; set; }
        public double ExcitationEnergy { get; set; }
        public bool IsStable { get; set; }
        public DecayMode DecayMode { get; set; }
        public double HalfLife { get; set; }
        public double CrossSection { get; set; }
        public double NuclearPotential { get; set; }
        public int CurrentPosition { get; set; }
    }
    
    public class NuclearInteraction
    {
        public LinguisticNucleus Nucleus1 { get; set; }
        public LinguisticNucleus Nucleus2 { get; set; }
        public double Distance { get; set; }
        public double CoulombForce { get; set; }
        public double NuclearForce { get; set; }
        public double WeakForce { get; set; }
        public double TotalForce { get; set; }
        public double InteractionEnergy { get; set; }
        public double TunnelingProbability { get; set; }
        public InteractionType InteractionType { get; set; }
        public double Strength { get; set; }
        public double CrossSection { get; set; }
    }
    
    public class NuclearReactionEvent
    {
        public NuclearInteraction Interaction { get; set; }
        public ReactionType ReactionType { get; set; }
        public double ReactionEnergy { get; set; }
        public List<LinguisticNucleus> Products { get; set; }
        public double QValue { get; set; }
        public double ThresholdEnergy { get; set; }
        public double ReactionProbability { get; set; }
        public double TimeScale { get; set; }
        public List<string> Byproducts { get; set; }
    }
    
    public class NuclearBindingEnergy
    {
        public double TotalBindingEnergy { get; set; }
        public double AverageBindingEnergyPerNucleon { get; set; }
        public double MassDefect { get; set; }
        public List<double> BindingEnergyCurve { get; set; }
        public List<int> MagicNumbers { get; set; }
        public ShellStructure ShellStructure { get; set; }
    }
    
    public class DecayProcess
    {
        public LinguisticNucleus ParentNucleus { get; set; }
        public DecayMode DecayMode { get; set; }
        public double DecayEnergy { get; set; }
        public List<DecayProduct> DecayProducts { get; set; }
        public double DecayConstant { get; set; }
        public double HalfLife { get; set; }
        public double MeanLifetime { get; set; }
        public double BranchingRatio { get; set; }
        public double DecayProbability { get; set; }
    }
    
    public class FusionEvent
    {
        public LinguisticNucleus Reactant1 { get; set; }
        public LinguisticNucleus Reactant2 { get; set; }
        public LinguisticNucleus Product { get; set; }
        public double FusionBarrier { get; set; }
        public double FusionEnergy { get; set; }
        public double EnergyReleased { get; set; }
        public double FusionProbability { get; set; }
        public double CrossSection { get; set; }
        public PlasmaConditions PlasmaConditions { get; set; }
    }
    
    public class FissionEvent
    {
        public LinguisticNucleus ParentNucleus { get; set; }
        public double FissionBarrier { get; set; }
        public double FissionEnergy { get; set; }
        public List<FissionProduct> FissionProducts { get; set; }
        public int NeutronsReleased { get; set; }
        public double EnergyReleased { get; set; }
        public double FissionProbability { get; set; }
        public double CriticalMass { get; set; }
        public double ChainReactionPotential { get; set; }
    }
    
    // فئات مساعدة
    public class NuclearForce
    {
        public string Type { get; set; }
        public double Range { get; set; }
        public double Strength { get; set; }
    }
    
    public class NuclearReaction
    {
        public string Type { get; set; }
        public double EnergyRelease { get; set; }
        public double Threshold { get; set; }
    }
    
    public class ChainReaction { }
    public class DecayProduct { public string Type { get; set; } public double Energy { get; set; } }
    public class FissionProduct { public int MassNumber { get; set; } }
    public class ShellStructure { public List<string> ShellLevels { get; set; } }
    public class PlasmaConditions { public double Temperature { get; set; } public double Density { get; set; } }
    
    public enum InteractionType
    {
        Strong,
        Electromagnetic,
        Weak,
        Fusion,
        Fission
    }
    
    public enum ReactionType
    {
        Fusion,
        Fission,
        Capture,
        Scattering,
        Decay
    }
    
    public enum DecayMode
    {
        Stable,
        Alpha,
        BetaMinus,
        BetaPlus,
        Gamma,
        ElectronCapture
    }
}