using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ArkBlock.Data
{
    #region [ArkBlock Json Data Type]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FreamWorkType
    {
        [EnumMember(Value = "keras")] Keras,
        [EnumMember(Value = "pytorch")] PyTorch
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LayerType
    {
        [EnumMember(Value = "dense")] Dense,
        [EnumMember(Value = "conv2d")] Conv2D,
        [EnumMember(Value = "maxpooling2d")] MaxPooling2D,
        [EnumMember(Value = "flatten")] Flatten,
        [EnumMember(Value = "dropout")] Dropout,
        [EnumMember(Value = "lstm")] LSTM,
        [EnumMember(Value = "embedding")] Embedding,
        [EnumMember(Value = "batchnormalization")] BatchNormalization,
        [EnumMember(Value = "activation")] Activation,
        [EnumMember(Value = "input")] Input
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum InputType
    {
        [EnumMember(Value = "mnist")] MNIST,
        [EnumMember(Value = "cifar10")] CIFAR10,
        [EnumMember(Value = "cifar100")] CIFAR100,

        [EnumMember(Value = "custom")] Custom
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OptimizerType
    {
        [EnumMember(Value = "sgd")] SGD,
        [EnumMember(Value = "adam")] Adam,
        [EnumMember(Value = "rmsprop")] RMSprop
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LossType
    {
        [EnumMember(Value = "categorical_crossentropy")] CategoricalCrossentropy,
        [EnumMember(Value = "mean_squared_error")] MeanSquaredError,
        [EnumMember(Value = "binary_crossentropy")] BinaryCrossentropy
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum MetricType
    {
        [EnumMember(Value = "accuracy")] Accuracy,
        [EnumMember(Value = "precision")] Precision,
        [EnumMember(Value = "recall")] Recall
    }
    #endregion
}
