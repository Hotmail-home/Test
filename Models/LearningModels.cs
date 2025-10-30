using System;
using System.Collections.Generic;
using System.Linq;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Represents a quantum neural network for continuous learning
    /// </summary>
    [Serializable]
    public class QuantumNeuralNetwork
    {
        public List<QuantumNeuron> Neurons { get; set; } = new List<QuantumNeuron>();
        public List<QuantumSynapse> Synapses { get; set; } = new List<QuantumSynapse>();
        public double LearningRate { get; set; } = 0.01;
        public double ActivationThreshold { get; set; } = 0.5;
        public int MaxConnections { get; set; } = 10;
        public DateTime LastTraining { get; set; } = DateTime.Now;

        public QuantumNeuralNetwork()
        {
            InitializeNetwork();
        }

        private void InitializeNetwork()
        {
            // Create initial neurons
            for (int i = 0; i < 100; i++)
            {
                Neurons.Add(new QuantumNeuron { Id = i, Type = NeuronType.Hidden });
            }
        }

        /// <summary>
        /// Add a new neuron to the network
        /// </summary>
        public void AddNeuron(NeuronType type = NeuronType.Hidden)
        {
            var neuron = new QuantumNeuron 
            { 
                Id = Neurons.Count, 
                Type = type,
                CreatedAt = DateTime.Now
            };
            Neurons.Add(neuron);
        }

        /// <summary>
        /// Create a synapse between two neurons
        /// </summary>
        public void CreateSynapse(int fromId, int toId, double initialStrength = 0.5)
        {
            var fromNeuron = Neurons.FirstOrDefault(n => n.Id == fromId);
            var toNeuron = Neurons.FirstOrDefault(n => n.Id == toId);

            if (fromNeuron != null && toNeuron != null)
            {
                var synapse = new QuantumSynapse
                {
                    FromNeuron = fromNeuron,
                    ToNeuron = toNeuron,
                    Strength = initialStrength,
                    CreatedAt = DateTime.Now
                };
                Synapses.Add(synapse);
            }
        }

        /// <summary>
        /// Process input through the network
        /// </summary>
        public double ProcessInput(List<double> inputs)
        {
            // Activate input neurons
            for (int i = 0; i < Math.Min(inputs.Count, Neurons.Count); i++)
            {
                Neurons[i].Activation = inputs[i];
                Neurons[i].LastActivated = DateTime.Now;
            }

            // Propagate through network
            PropagateActivation();

            // Get output from last neuron
            return Neurons.LastOrDefault()?.Activation ?? 0.0;
        }

        private void PropagateActivation()
        {
            foreach (var synapse in Synapses)
            {
                double activation = synapse.FromNeuron.Activation * synapse.Strength;
                synapse.ToNeuron.Activation += activation;
                synapse.LastUsed = DateTime.Now;
            }

            // Apply activation function
            foreach (var neuron in Neurons)
            {
                neuron.Activation = Sigmoid(neuron.Activation - ActivationThreshold);
            }
        }

        private double Sigmoid(double x)
        {
            return 1.0 / (1.0 + Math.Exp(-x));
        }

        /// <summary>
        /// Train the network with reinforcement learning
        /// </summary>
        public void Train(List<double> inputs, double expectedOutput, double reward)
        {
            double actualOutput = ProcessInput(inputs);
            double error = expectedOutput - actualOutput;

            // Update synapses based on reward and error
            foreach (var synapse in Synapses)
            {
                double delta = LearningRate * error * reward * synapse.FromNeuron.Activation;
                synapse.Strength += delta;
                synapse.Strength = Math.Max(0.0, Math.Min(1.0, synapse.Strength));
                synapse.UsageCount++;
            }

            LastTraining = DateTime.Now;
        }

        /// <summary>
        /// Prune weak connections (selective forgetting)
        /// </summary>
        public void PruneWeakConnections(double threshold = 0.1)
        {
            Synapses.RemoveAll(s => s.Strength < threshold && 
                                   (DateTime.Now - s.LastUsed).TotalDays > 30);
        }

        /// <summary>
        /// Strengthen frequently used connections
        /// </summary>
        public void StrengthenUsedConnections()
        {
            foreach (var synapse in Synapses)
            {
                if (synapse.UsageCount > 100)
                {
                    synapse.Strength = Math.Min(1.0, synapse.Strength * 1.01);
                }
            }
        }
    }

    /// <summary>
    /// Represents a quantum neuron with quantum properties
    /// </summary>
    [Serializable]
    public class QuantumNeuron
    {
        public int Id { get; set; }
        public NeuronType Type { get; set; }
        public double Activation { get; set; } = 0.0;
        public double QuantumState { get; set; } = 0.0;
        public double EntanglementLevel { get; set; } = 0.0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastActivated { get; set; } = DateTime.Now;
        public List<string> Memories { get; set; } = new List<string>();
        public double Importance { get; set; } = 0.5;

        /// <summary>
        /// Apply quantum superposition to neuron state
        /// </summary>
        public void ApplySuperposition(double amplitude)
        {
            QuantumState = (QuantumState + amplitude) / 2.0;
            QuantumState = Math.Max(0.0, Math.Min(1.0, QuantumState));
        }

        /// <summary>
        /// Collapse quantum state to classical state
        /// </summary>
        public void CollapseState()
        {
            Activation = QuantumState > 0.5 ? 1.0 : 0.0;
            QuantumState = 0.0;
        }

        /// <summary>
        /// Store a memory in this neuron
        /// </summary>
        public void StoreMemory(string memory)
        {
            if (!Memories.Contains(memory))
            {
                Memories.Add(memory);
                Importance += 0.1;
            }
        }
    }

    /// <summary>
    /// Represents a quantum synapse between neurons
    /// </summary>
    [Serializable]
    public class QuantumSynapse
    {
        public QuantumNeuron FromNeuron { get; set; }
        public QuantumNeuron ToNeuron { get; set; }
        public double Strength { get; set; } = 0.5;
        public double QuantumCoherence { get; set; } = 1.0;
        public double EntanglementLevel { get; set; } = 0.0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastUsed { get; set; } = DateTime.Now;
        public int UsageCount { get; set; } = 0;
        public List<string> AssociatedConcepts { get; set; } = new List<string>();

        /// <summary>
        /// Apply quantum entanglement to synapse
        /// </summary>
        public void ApplyEntanglement(double level)
        {
            EntanglementLevel = Math.Max(0.0, Math.Min(1.0, level));
            QuantumCoherence *= (1.0 + EntanglementLevel * 0.1);
        }

        /// <summary>
        /// Decay synapse strength over time (forgetting)
        /// </summary>
        public void Decay(double decayRate = 0.001)
        {
            double daysSinceLastUse = (DateTime.Now - LastUsed).TotalDays;
            Strength *= Math.Exp(-decayRate * daysSinceLastUse);
            Strength = Math.Max(0.0, Strength);
        }
    }

    /// <summary>
    /// Types of neurons in the quantum network
    /// </summary>
    public enum NeuronType
    {
        Input, Hidden, Output, Memory, Emotional, Creative, Logical
    }

    /// <summary>
    /// Represents continuous learning and adaptation system
    /// </summary>
    [Serializable]
    public class ContinuousLearningSystem
    {
        public QuantumNeuralNetwork NeuralNetwork { get; set; } = new QuantumNeuralNetwork();
        public Dictionary<string, double> ConceptStrengths { get; set; } = new Dictionary<string, double>();
        public List<LearningExperience> Experiences { get; set; } = new List<LearningExperience>();
        public double AdaptationRate { get; set; } = 0.1;
        public DateTime LastAdaptation { get; set; } = DateTime.Now;

        /// <summary>
        /// Learn from a new experience
        /// </summary>
        public void LearnFromExperience(string context, string action, double outcome)
        {
            var experience = new LearningExperience
            {
                Context = context,
                Action = action,
                Outcome = outcome,
                Timestamp = DateTime.Now
            };

            Experiences.Add(experience);

            // Update concept strengths
            UpdateConceptStrengths(context, outcome);

            // Train neural network
            TrainNetwork(context, action, outcome);

            // Adapt system parameters
            AdaptSystem();

            LastAdaptation = DateTime.Now;
        }

        private void UpdateConceptStrengths(string context, double outcome)
        {
            var concepts = ExtractConcepts(context);
            foreach (var concept in concepts)
            {
                if (!ConceptStrengths.ContainsKey(concept))
                    ConceptStrengths[concept] = 0.5;

                // Update strength based on outcome
                ConceptStrengths[concept] += AdaptationRate * outcome;
                ConceptStrengths[concept] = Math.Max(0.0, Math.Min(1.0, ConceptStrengths[concept]));
            }
        }

        private List<string> ExtractConcepts(string text)
        {
            // Simple concept extraction (can be enhanced with NLP)
            return text.Split(new[] { ' ', '.', ',', ';', ':', '!', '?' }, 
                             StringSplitOptions.RemoveEmptyEntries)
                      .Where(word => word.Length > 3)
                      .Distinct()
                      .ToList();
        }

        private void TrainNetwork(string context, string action, double outcome)
        {
            var inputs = ConvertContextToInputs(context);
            double expectedOutput = outcome > 0 ? 1.0 : 0.0;
            double reward = Math.Abs(outcome);

            NeuralNetwork.Train(inputs, expectedOutput, reward);
        }

        private List<double> ConvertContextToInputs(string context)
        {
            var concepts = ExtractConcepts(context);
            var inputs = new List<double>();

            foreach (var concept in concepts)
            {
                double strength;
                ConceptStrengths.TryGetValue(concept, out strength);
                if (strength == 0) strength = 0.5; // Default value
                inputs.Add(strength);
            }

            return inputs;
        }

        private void AdaptSystem()
        {
            // Prune old experiences
            if (Experiences.Count > 10000)
            {
                Experiences = Experiences.Skip(Experiences.Count - 5000).ToList();
            }

            // Strengthen neural connections
            NeuralNetwork.StrengthenUsedConnections();

            // Prune weak connections
            NeuralNetwork.PruneWeakConnections();
        }

        /// <summary>
        /// Get prediction for a given context
        /// </summary>
        public double GetPrediction(string context)
        {
            var inputs = ConvertContextToInputs(context);
            return NeuralNetwork.ProcessInput(inputs);
        }

        /// <summary>
        /// Get learning progress statistics
        /// </summary>
        public LearningProgress GetLearningProgress()
        {
            var recentExperiences = Experiences.Where(e => 
                (DateTime.Now - e.Timestamp).TotalDays < 7).ToList();

            return new LearningProgress
            {
                TotalExperiences = Experiences.Count,
                RecentExperiences = recentExperiences.Count,
                AverageOutcome = recentExperiences.Any() ? 
                    recentExperiences.Average(e => e.Outcome) : 0.0,
                ConceptCount = ConceptStrengths.Count,
                NetworkSize = NeuralNetwork.Neurons.Count,
                ConnectionCount = NeuralNetwork.Synapses.Count,
                LastLearning = LastAdaptation
            };
        }
    }

    /// <summary>
    /// Represents a learning experience
    /// </summary>
    [Serializable]
    public class LearningExperience
    {
        public string Context { get; set; }
        public string Action { get; set; }
        public double Outcome { get; set; }
        public DateTime Timestamp { get; set; }
        public double Confidence { get; set; } = 1.0;
        public List<string> Tags { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents learning progress statistics
    /// </summary>
    [Serializable]
    public class LearningProgress
    {
        public int TotalExperiences { get; set; }
        public int RecentExperiences { get; set; }
        public double AverageOutcome { get; set; }
        public int ConceptCount { get; set; }
        public int NetworkSize { get; set; }
        public int ConnectionCount { get; set; }
        public DateTime LastLearning { get; set; }

        public double GetLearningEfficiency()
        {
            return RecentExperiences > 0 ? AverageOutcome : 0.0;
        }

        public double GetNetworkComplexity()
        {
            return NetworkSize > 0 ? (double)ConnectionCount / NetworkSize : 0.0;
        }
    }
}