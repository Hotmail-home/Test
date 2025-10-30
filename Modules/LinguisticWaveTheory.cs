using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AtomicLinguisticSystem.Modules
{
    /// <summary>
    /// وحدة نظرية الموجات اللغوية - تحليل النصوص كموجات متداخلة
    /// </summary>
    public class LinguisticWaveTheory
    {
        private readonly Dictionary<string, WaveProperties> _waveDatabase;
        private readonly Dictionary<string, Complex> _waveInterference;
        private readonly Dictionary<string, WaveResonance> _resonancePatterns;
        
        public LinguisticWaveTheory()
        {
            _waveDatabase = new Dictionary<string, WaveProperties>();
            _waveInterference = new Dictionary<string, Complex>();
            _resonancePatterns = new Dictionary<string, WaveResonance>();
            InitializeWavePatterns();
        }
        
        /// <summary>
        /// تحليل الموجة اللغوية للنص
        /// </summary>
        public WaveAnalysisResult AnalyzeLinguisticWave(string text)
        {
            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var waveComponents = new List<WaveComponent>();
            var interferencePattern = Complex.Zero;
            
            foreach (var word in words)
            {
                var wave = GenerateWordWave(word);
                waveComponents.Add(wave);
                interferencePattern += wave.Amplitude * Complex.Exp(new Complex(0, wave.Phase));
            }
            
            var resonance = CalculateResonance(waveComponents);
            var coherence = CalculateCoherence(waveComponents);
            var harmonics = CalculateHarmonics(waveComponents);
            
            return new WaveAnalysisResult
            {
                Text = text,
                WaveComponents = waveComponents,
                InterferencePattern = interferencePattern,
                Resonance = resonance,
                Coherence = coherence,
                Harmonics = harmonics,
                DominantFrequency = CalculateDominantFrequency(waveComponents),
                WaveformStability = CalculateWaveformStability(waveComponents),
                EnergyDistribution = CalculateEnergyDistribution(waveComponents)
            };
        }
        
        /// <summary>
        /// توليد موجة الكلمة
        /// </summary>
        private WaveComponent GenerateWordWave(string word)
        {
            if (!_waveDatabase.ContainsKey(word))
            {
                _waveDatabase[word] = CalculateWaveProperties(word);
            }
            
            var properties = _waveDatabase[word];
            var frequency = properties.BaseFrequency;
            var amplitude = properties.Amplitude;
            var phase = properties.Phase;
            var wavelength = properties.Wavelength;
            
            return new WaveComponent
            {
                Word = word,
                Frequency = frequency,
                Amplitude = new Complex(amplitude, phase),
                Phase = phase,
                Wavelength = wavelength,
                WaveType = DetermineWaveType(word),
                Energy = CalculateWaveEnergy(frequency, amplitude)
            };
        }
        
        /// <summary>
        /// حساب خصائص الموجة
        /// </summary>
        private WaveProperties CalculateWaveProperties(string word)
        {
            var frequency = CalculateBaseFrequency(word);
            var amplitude = CalculateAmplitude(word);
            var phase = CalculatePhase(word);
            var wavelength = CalculateWavelength(frequency);
            
            return new WaveProperties
            {
                BaseFrequency = frequency,
                Amplitude = amplitude,
                Phase = phase,
                Wavelength = wavelength,
                WaveComplexity = CalculateWaveComplexity(word),
                ModulationType = DetermineModulationType(word)
            };
        }
        
        /// <summary>
        /// حساب التداخل الموجي
        /// </summary>
        public WaveInterferenceResult CalculateWaveInterference(List<WaveComponent> waves)
        {
            var interferenceMatrix = new Complex[waves.Count, waves.Count];
            var constructiveInterference = new List<WaveInterference>();
            var destructiveInterference = new List<WaveInterference>();
            
            for (int i = 0; i < waves.Count; i++)
            {
                for (int j = i; j < waves.Count; j++)
                {
                    var interference = CalculateInterference(waves[i], waves[j]);
                    interferenceMatrix[i, j] = interference;
                    interferenceMatrix[j, i] = interference;
                    
                    if (interference.Magnitude > 0.7)
                    {
                        constructiveInterference.Add(new WaveInterference
                        {
                            Wave1 = waves[i],
                            Wave2 = waves[j],
                            InterferenceType = InterferenceType.Constructive,
                            Strength = interference.Magnitude
                        });
                    }
                    else if (interference.Magnitude < 0.3)
                    {
                        destructiveInterference.Add(new WaveInterference
                        {
                            Wave1 = waves[i],
                            Wave2 = waves[j],
                            InterferenceType = InterferenceType.Destructive,
                            Strength = interference.Magnitude
                        });
                    }
                }
            }
            
            return new WaveInterferenceResult
            {
                InterferenceMatrix = interferenceMatrix,
                ConstructiveInterference = constructiveInterference,
                DestructiveInterference = destructiveInterference,
                OverallCoherence = CalculateOverallCoherence(interferenceMatrix)
            };
        }
        
        /// <summary>
        /// حساب الرنين الموجي
        /// </summary>
        private WaveResonance CalculateResonance(List<WaveComponent> waves)
        {
            var resonanceFrequencies = new List<double>();
            var resonanceStrengths = new List<double>();
            
            for (int i = 0; i < waves.Count; i++)
            {
                for (int j = i + 1; j < waves.Count; j++)
                {
                    var freqRatio = waves[i].Frequency / waves[j].Frequency;
                    if (Math.Abs(freqRatio - Math.Round(freqRatio)) < 0.1)
                    {
                        resonanceFrequencies.Add(waves[i].Frequency);
                        resonanceStrengths.Add(Math.Abs(waves[i].Amplitude.Magnitude * waves[j].Amplitude.Magnitude));
                    }
                }
            }
            
            return new WaveResonance
            {
                ResonanceFrequencies = resonanceFrequencies,
                ResonanceStrengths = resonanceStrengths,
                PrimaryResonance = resonanceFrequencies.Any() ? resonanceFrequencies[0] : 0,
                ResonanceQuality = resonanceStrengths.Any() ? resonanceStrengths.Average() : 0
            };
        }
        
        /// <summary>
        /// حساب التماسك الموجي
        /// </summary>
        private double CalculateCoherence(List<WaveComponent> waves)
        {
            if (waves.Count < 2) return 1.0;
            
            var totalCoherence = 0.0;
            var coherenceCount = 0;
            
            for (int i = 0; i < waves.Count; i++)
            {
                for (int j = i + 1; j < waves.Count; j++)
                {
                    var phaseDiff = Math.Abs(waves[i].Phase - waves[j].Phase);
                    var coherence = Math.Cos(phaseDiff);
                    totalCoherence += coherence;
                    coherenceCount++;
                }
            }
            
            return coherenceCount > 0 ? totalCoherence / coherenceCount : 0;
        }
        
        /// <summary>
        /// حساب التوافقيات
        /// </summary>
        private List<HarmonicComponent> CalculateHarmonics(List<WaveComponent> waves)
        {
            var harmonics = new List<HarmonicComponent>();
            var fundamentalFreq = waves.Min(w => w.Frequency);
            
            for (int n = 2; n <= 10; n++)
            {
                var harmonicFreq = fundamentalFreq * n;
                var harmonicWaves = waves.Where(w => Math.Abs(w.Frequency - harmonicFreq) < 0.1 * harmonicFreq).ToList();
                
                if (harmonicWaves.Any())
                {
                    harmonics.Add(new HarmonicComponent
                    {
                        HarmonicNumber = n,
                        Frequency = harmonicFreq,
                        Amplitude = harmonicWaves.Sum(w => w.Amplitude.Magnitude),
                        Phase = harmonicWaves.Average(w => w.Phase),
                        ContributingWaves = harmonicWaves
                    });
                }
            }
            
            return harmonics;
        }
        
        /// <summary>
        /// حساب التداخل بين موجتين
        /// </summary>
        private Complex CalculateInterference(WaveComponent wave1, WaveComponent wave2)
        {
            var phaseDiff = wave1.Phase - wave2.Phase;
            var freqDiff = wave1.Frequency - wave2.Frequency;
            var interference = wave1.Amplitude * wave2.Amplitude * Complex.Exp(new Complex(0, phaseDiff));
            
            return interference * Math.Exp(-Math.Abs(freqDiff) / 1000);
        }
        
        /// <summary>
        /// حساب التماسك العام
        /// </summary>
        private double CalculateOverallCoherence(Complex[,] interferenceMatrix)
        {
            var size = interferenceMatrix.GetLength(0);
            var totalCoherence = 0.0;
            
            for (int i = 0; i < size; i++)
            {
                for (int j = i + 1; j < size; j++)
                {
                    totalCoherence += interferenceMatrix[i, j].Magnitude;
                }
            }
            
            var maxPossibleCoherence = size * (size - 1) / 2;
            return maxPossibleCoherence > 0 ? totalCoherence / maxPossibleCoherence : 0;
        }
        
        /// <summary>
        /// حساب التردد الأساسي
        /// </summary>
        private double CalculateBaseFrequency(string word)
        {
            var charValues = word.Select(c => (int)c).ToList();
            var avgValue = charValues.Average();
            return 100 + avgValue * 2.5;
        }
        
        /// <summary>
        /// حساب السعة
        /// </summary>
        private double CalculateAmplitude(string word)
        {
            var length = word.Length;
            var complexity = word.Distinct().Count();
            return Math.Sqrt(length * complexity) * 0.1;
        }
        
        /// <summary>
        /// حساب الطور
        /// </summary>
        private double CalculatePhase(string word)
        {
            var hash = word.GetHashCode();
            return (hash % 360) * Math.PI / 180;
        }
        
        /// <summary>
        /// حساب الطول الموجي
        /// </summary>
        private double CalculateWavelength(double frequency)
        {
            return 300000000 / frequency; // سرعة الضوء / التردد
        }
        
        /// <summary>
        /// تحديد نوع الموجة
        /// </summary>
        private WaveType DetermineWaveType(string word)
        {
            if (word.Length <= 3) return WaveType.Simple;
            if (word.Length <= 6) return WaveType.Complex;
            return WaveType.Superposition;
        }
        
        /// <summary>
        /// حساب طاقة الموجة
        /// </summary>
        private double CalculateWaveEnergy(double frequency, double amplitude)
        {
            return 6.626e-34 * frequency * Math.Pow(amplitude, 2); // E = hνA²
        }
        
        /// <summary>
        /// حساب تعقيد الموجة
        /// </summary>
        private double CalculateWaveComplexity(string word)
        {
            var uniqueChars = word.Distinct().Count();
            var totalChars = word.Length;
            return (double)uniqueChars / totalChars;
        }
        
        /// <summary>
        /// تحديد نوع التضمين
        /// </summary>
        private ModulationType DetermineModulationType(string word)
        {
            var hasVowels = word.Any(c => "aeiouAEIOU".Contains(c));
            var hasRepeats = word.GroupBy(c => c).Any(g => g.Count() > 1);
            
            if (hasVowels && hasRepeats) return ModulationType.FrequencyAmplitude;
            if (hasVowels) return ModulationType.Frequency;
            if (hasRepeats) return ModulationType.Amplitude;
            return ModulationType.Phase;
        }
        
        /// <summary>
        /// حساب التردد المهيمن
        /// </summary>
        private double CalculateDominantFrequency(List<WaveComponent> waves)
        {
            return waves.OrderByDescending(w => w.Amplitude.Magnitude).First().Frequency;
        }
        
        /// <summary>
        /// حساب استقرار شكل الموجة
        /// </summary>
        private double CalculateWaveformStability(List<WaveComponent> waves)
        {
            var frequencies = waves.Select(w => w.Frequency).ToList();
            var avgFreq = frequencies.Average();
            var variance = frequencies.Sum(f => Math.Pow(f - avgFreq, 2)) / frequencies.Count;
            return 1.0 / (1.0 + variance);
        }
        
        /// <summary>
        /// حساب توزيع الطاقة
        /// </summary>
        private EnergyDistribution CalculateEnergyDistribution(List<WaveComponent> waves)
        {
            var totalEnergy = waves.Sum(w => w.Energy);
            var energyByFrequency = new Dictionary<string, double>();
            var energyByWaveType = new Dictionary<WaveType, double>();
            
            foreach (var wave in waves)
            {
                var freqBand = GetFrequencyBand(wave.Frequency);
                if (energyByFrequency.ContainsKey(freqBand))
                    energyByFrequency[freqBand] += wave.Energy;
                else
                    energyByFrequency[freqBand] = wave.Energy;
                    
                if (energyByWaveType.ContainsKey(wave.WaveType))
                    energyByWaveType[wave.WaveType] += wave.Energy;
                else
                    energyByWaveType[wave.WaveType] = wave.Energy;
            }
            
            return new EnergyDistribution
            {
                TotalEnergy = totalEnergy,
                EnergyByFrequency = energyByFrequency,
                EnergyByWaveType = energyByWaveType,
                Entropy = CalculateEnergyEntropy(energyByFrequency.Values.ToList())
            };
        }
        
        /// <summary>
        /// الحصول على نطاق التردد
        /// </summary>
        private string GetFrequencyBand(double frequency)
        {
            if (frequency < 500) return "Low";
            if (frequency < 2000) return "Medium";
            return "High";
        }
        
        /// <summary>
        /// حساب إنتروبيا الطاقة
        /// </summary>
        private double CalculateEnergyEntropy(List<double> energies)
        {
            var totalEnergy = energies.Sum();
            if (totalEnergy == 0) return 0;
            
            var entropy = 0.0;
            foreach (var energy in energies)
            {
                if (energy > 0)
                {
                    var probability = energy / totalEnergy;
                    entropy -= probability * Math.Log(probability);
                }
            }
            
            return entropy;
        }
        
        /// <summary>
        /// تهيئة الأنماط الموجية
        /// </summary>
        private void InitializeWavePatterns()
        {
            // تهيئة الأنماط الموجية الشائعة في اللغة العربية
            _resonancePatterns["common"] = new WaveResonance
            {
                ResonanceFrequencies = new List<double> { 440, 880, 1320 },
                ResonanceStrengths = new List<double> { 0.8, 0.6, 0.4 },
                PrimaryResonance = 440,
                ResonanceQuality = 0.7
            };
        }
    }
    
    /// <summary>
    /// خصائص الموجة
    /// </summary>
    public class WaveProperties
    {
        public double BaseFrequency { get; set; }
        public double Amplitude { get; set; }
        public double Phase { get; set; }
        public double Wavelength { get; set; }
        public double WaveComplexity { get; set; }
        public ModulationType ModulationType { get; set; }
    }
    
    /// <summary>
    /// مكون الموجة
    /// </summary>
    public class WaveComponent
    {
        public string Word { get; set; }
        public double Frequency { get; set; }
        public Complex Amplitude { get; set; }
        public double Phase { get; set; }
        public double Wavelength { get; set; }
        public WaveType WaveType { get; set; }
        public double Energy { get; set; }
    }
    
    /// <summary>
    /// نتيجة تحليل الموجة
    /// </summary>
    public class WaveAnalysisResult
    {
        public string Text { get; set; }
        public List<WaveComponent> WaveComponents { get; set; }
        public Complex InterferencePattern { get; set; }
        public WaveResonance Resonance { get; set; }
        public double Coherence { get; set; }
        public List<HarmonicComponent> Harmonics { get; set; }
        public double DominantFrequency { get; set; }
        public double WaveformStability { get; set; }
        public EnergyDistribution EnergyDistribution { get; set; }
    }
    
    /// <summary>
    /// الرنين الموجي
    /// </summary>
    public class WaveResonance
    {
        public List<double> ResonanceFrequencies { get; set; }
        public List<double> ResonanceStrengths { get; set; }
        public double PrimaryResonance { get; set; }
        public double ResonanceQuality { get; set; }
    }
    
    /// <summary>
    /// المكون التوافقي
    /// </summary>
    public class HarmonicComponent
    {
        public int HarmonicNumber { get; set; }
        public double Frequency { get; set; }
        public double Amplitude { get; set; }
        public double Phase { get; set; }
        public List<WaveComponent> ContributingWaves { get; set; }
    }
    
    /// <summary>
    /// نتيجة التداخل الموجي
    /// </summary>
    public class WaveInterferenceResult
    {
        public Complex[,] InterferenceMatrix { get; set; }
        public List<WaveInterference> ConstructiveInterference { get; set; }
        public List<WaveInterference> DestructiveInterference { get; set; }
        public double OverallCoherence { get; set; }
    }
    
    /// <summary>
    /// تداخل الموجات
    /// </summary>
    public class WaveInterference
    {
        public WaveComponent Wave1 { get; set; }
        public WaveComponent Wave2 { get; set; }
        public InterferenceType InterferenceType { get; set; }
        public double Strength { get; set; }
    }
    
    /// <summary>
    /// توزيع الطاقة
    /// </summary>
    public class EnergyDistribution
    {
        public double TotalEnergy { get; set; }
        public Dictionary<string, double> EnergyByFrequency { get; set; }
        public Dictionary<WaveType, double> EnergyByWaveType { get; set; }
        public double Entropy { get; set; }
    }
    
    /// <summary>
    /// أنواع الموجات
    /// </summary>
    public enum WaveType
    {
        Simple,
        Complex,
        Superposition,
        Standing,
        Traveling
    }
    
    /// <summary>
    /// أنواع التضمين
    /// </summary>
    public enum ModulationType
    {
        Amplitude,
        Frequency,
        Phase,
        FrequencyAmplitude
    }
    
    /// <summary>
    /// أنواع التداخل
    /// </summary>
    public enum InterferenceType
    {
        Constructive,
        Destructive,
        Partial
    }
}