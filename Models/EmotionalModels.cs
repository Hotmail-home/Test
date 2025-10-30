using System;
using System.Collections.Generic;
using System.Linq;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Represents emotional states in the physical linguistic system
    /// </summary>
    [Serializable]
    public enum EmotionalState
    {
        Neutral, Joy, Sadness, Anger, Fear, Surprise, Disgust, Love, Hope, Anxiety,
        Pride, Shame, Guilt, Gratitude, Compassion, Jealousy, Envy, Contentment,
        Excitement, Calm, Confusion, Curiosity, Determination, Frustration
    }

    /// <summary>
    /// Represents emotional spectrum with quantum properties
    /// </summary>
    [Serializable]
    public class EmotionalSpectrum
    {
        public Dictionary<EmotionalState, double> EmotionalAmplitudes { get; set; } = new Dictionary<EmotionalState, double>();
        public double DominantFrequency { get; set; }
        public double EmotionalEntropy { get; set; }
        public double CoherenceLevel { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public EmotionalSpectrum()
        {
            InitializeEmotionalStates();
        }

        private void InitializeEmotionalStates()
        {
            foreach (EmotionalState state in Enum.GetValues(typeof(EmotionalState)))
            {
                EmotionalAmplitudes[state] = 0.0;
            }
            EmotionalAmplitudes[EmotionalState.Neutral] = 1.0;
        }

        /// <summary>
        /// Set emotional amplitude for a specific state
        /// </summary>
        public void SetEmotionalAmplitude(EmotionalState state, double amplitude)
        {
            EmotionalAmplitudes[state] = Math.Max(0.0, Math.Min(1.0, amplitude));
            CalculateEmotionalProperties();
            LastUpdated = DateTime.Now;
        }

        /// <summary>
        /// Get dominant emotional state
        /// </summary>
        public EmotionalState GetDominantEmotion()
        {
            return EmotionalAmplitudes.OrderByDescending(kvp => kvp.Value).First().Key;
        }

        /// <summary>
        /// Calculate emotional resonance with another spectrum
        /// </summary>
        public double CalculateResonance(EmotionalSpectrum other)
        {
            if (other == null) return 0.0;

            double resonance = 0.0;
            foreach (var emotion in EmotionalAmplitudes.Keys)
            {
                resonance += EmotionalAmplitudes[emotion] * other.EmotionalAmplitudes[emotion];
            }

            return resonance / EmotionalAmplitudes.Count;
        }

        /// <summary>
        /// Apply emotional interference (quantum superposition)
        /// </summary>
        public void ApplyInterference(EmotionalSpectrum other, double strength = 0.5)
        {
            if (other == null) return;

            foreach (var emotion in EmotionalAmplitudes.Keys)
            {
                double interference = strength * other.EmotionalAmplitudes[emotion];
                double current = EmotionalAmplitudes[emotion];
                
                // Quantum interference pattern
                EmotionalAmplitudes[emotion] = current + interference * Math.Cos(current * Math.PI);
            }

            NormalizeEmotions();
            CalculateEmotionalProperties();
        }

        private void NormalizeEmotions()
        {
            double sum = EmotionalAmplitudes.Values.Sum();
            if (sum > 0)
            {
                foreach (var key in EmotionalAmplitudes.Keys.ToList())
                {
                    EmotionalAmplitudes[key] /= sum;
                }
            }
        }

        private void CalculateEmotionalProperties()
        {
            // Calculate dominant frequency
            var dominant = GetDominantEmotion();
            DominantFrequency = EmotionalAmplitudes[dominant];

            // Calculate emotional entropy
            EmotionalEntropy = 0.0;
            foreach (var amplitude in EmotionalAmplitudes.Values)
            {
                if (amplitude > 0)
                    EmotionalEntropy -= amplitude * Math.Log(amplitude);
            }

            // Calculate coherence level
            double variance = CalculateVariance();
            CoherenceLevel = 1.0 - variance;
        }

        private double CalculateVariance()
        {
            double mean = EmotionalAmplitudes.Values.Average();
            double sumSquaredDiffs = EmotionalAmplitudes.Values.Sum(v => Math.Pow(v - mean, 2));
            return sumSquaredDiffs / EmotionalAmplitudes.Count;
        }
    }

    /// <summary>
    /// Represents emotional intelligence properties
    /// </summary>
    [Serializable]
    public class EmotionalIntelligence
    {
        public double EmpathyLevel { get; set; } = 0.5;
        public double EmotionalAwareness { get; set; } = 0.5;
        public double SocialUnderstanding { get; set; } = 0.5;
        public double EmotionalRegulation { get; set; } = 0.5;
        public double MotivationLevel { get; set; } = 0.5;
        public double AdaptabilityLevel { get; set; } = 0.5;

        /// <summary>
        /// Calculate overall emotional intelligence quotient
        /// </summary>
        public double CalculateEIQ()
        {
            return (EmpathyLevel + EmotionalAwareness + SocialUnderstanding + 
                   EmotionalRegulation + MotivationLevel + AdaptabilityLevel) / 6.0;
        }

        /// <summary>
        /// Improve emotional intelligence through learning
        /// </summary>
        public void ImproveEmotionalIntelligence(string experience, double impact = 0.1)
        {
            switch (experience.ToLower())
            {
                case "empathy":
                    EmpathyLevel = Math.Min(1.0, EmpathyLevel + impact);
                    break;
                case "awareness":
                    EmotionalAwareness = Math.Min(1.0, EmotionalAwareness + impact);
                    break;
                case "social":
                    SocialUnderstanding = Math.Min(1.0, SocialUnderstanding + impact);
                    break;
                case "regulation":
                    EmotionalRegulation = Math.Min(1.0, EmotionalRegulation + impact);
                    break;
                case "motivation":
                    MotivationLevel = Math.Min(1.0, MotivationLevel + impact);
                    break;
                case "adaptability":
                    AdaptabilityLevel = Math.Min(1.0, AdaptabilityLevel + impact);
                    break;
            }
        }
    }

    /// <summary>
    /// Represents emotional gravity and attraction between linguistic elements
    /// </summary>
    [Serializable]
    public class EmotionalGravity
    {
        public Dictionary<string, double> EmotionalMasses { get; set; } = new Dictionary<string, double>();
        public double GravitationalConstant { get; set; } = 1.0;

        /// <summary>
        /// Calculate emotional gravitational force between two concepts
        /// </summary>
        public double CalculateGravitationalForce(string concept1, string concept2, double distance)
        {
            if (!EmotionalMasses.ContainsKey(concept1) || !EmotionalMasses.ContainsKey(concept2))
                return 0.0;

            double mass1 = EmotionalMasses[concept1];
            double mass2 = EmotionalMasses[concept2];

            // Newton's law of gravitation adapted for emotions
            double force = GravitationalConstant * (mass1 * mass2) / Math.Pow(distance, 2);
            return force;
        }

        /// <summary>
        /// Set emotional mass for a concept
        /// </summary>
        public void SetEmotionalMass(string concept, double mass)
        {
            EmotionalMasses[concept] = Math.Max(0.0, mass);
        }

        /// <summary>
        /// Get emotional field strength at a point
        /// </summary>
        public double GetFieldStrength(string point, Dictionary<string, double> conceptPositions)
        {
            double totalField = 0.0;

            foreach (var concept in EmotionalMasses.Keys)
            {
                if (conceptPositions.ContainsKey(concept))
                {
                    double pointPosition;
                    conceptPositions.TryGetValue(point, out pointPosition);
                    double distance = Math.Abs(conceptPositions[concept] - pointPosition);
                    double force = CalculateGravitationalForce(concept, point, distance);
                    totalField += force;
                }
            }

            return totalField;
        }
    }

    /// <summary>
    /// Represents emotional momentum and dynamics
    /// </summary>
    [Serializable]
    public class EmotionalMomentum
    {
        public double CurrentMomentum { get; set; } = 0.0;
        public EmotionalState Direction { get; set; } = EmotionalState.Neutral;
        public double Velocity { get; set; } = 0.0;
        public double Acceleration { get; set; } = 0.0;

        /// <summary>
        /// Apply emotional force to change momentum
        /// </summary>
        public void ApplyForce(double force, EmotionalState direction)
        {
            Acceleration = force;
            Velocity += Acceleration;
            CurrentMomentum = Velocity;
            Direction = direction;
        }

        /// <summary>
        /// Apply emotional damping (resistance)
        /// </summary>
        public void ApplyDamping(double dampingFactor = 0.1)
        {
            Velocity *= (1.0 - dampingFactor);
            CurrentMomentum = Velocity;
            if (Math.Abs(Velocity) < 0.01)
            {
                Velocity = 0.0;
                Direction = EmotionalState.Neutral;
            }
        }

        /// <summary>
        /// Calculate emotional kinetic energy
        /// </summary>
        public double CalculateKineticEnergy()
        {
            return 0.5 * Math.Pow(Velocity, 2);
        }
    }

    /// <summary>
    /// Represents emotional stability and balance
    /// </summary>
    [Serializable]
    public class EmotionalStability
    {
        public double StabilityLevel { get; set; } = 0.5;
        public double BalanceThreshold { get; set; } = 0.3;
        public List<EmotionalState> DominantStates { get; set; } = new List<EmotionalState>();
        public double VolatilityIndex { get; set; } = 0.5;

        /// <summary>
        /// Calculate emotional stability from spectrum
        /// </summary>
        public double CalculateStability(EmotionalSpectrum spectrum)
        {
            if (spectrum == null) return 0.0;

            // Stability based on coherence and entropy
            double coherence = spectrum.CoherenceLevel;
            double entropy = spectrum.EmotionalEntropy;

            // High coherence and moderate entropy indicate stability
            double stability = coherence * Math.Exp(-entropy / 2.0);
            
            StabilityLevel = Math.Max(0.0, Math.Min(1.0, stability));
            return StabilityLevel;
        }

        /// <summary>
        /// Check if emotional state is balanced
        /// </summary>
        public bool IsBalanced(EmotionalSpectrum spectrum)
        {
            double stability = CalculateStability(spectrum);
            return stability >= BalanceThreshold;
        }

        /// <summary>
        /// Get emotional volatility
        /// </summary>
        public double CalculateVolatility(EmotionalSpectrum spectrum)
        {
            if (spectrum == null) return 0.0;

            // Volatility based on emotional entropy and dominant frequency
            double entropyFactor = spectrum.EmotionalEntropy;
            double dominanceFactor = 1.0 - spectrum.DominantFrequency;

            VolatilityIndex = (entropyFactor + dominanceFactor) / 2.0;
            return VolatilityIndex;
        }
    }
}