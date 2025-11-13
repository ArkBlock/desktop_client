using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ArkBlock.Datas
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
        // Basic
        [EnumMember(Value = "input")] Input,
        [EnumMember(Value = "dense")] Dense,
        [EnumMember(Value = "activation")] Activation,

        // Convolution
        [EnumMember(Value = "conv1d")] Conv1D,
        [EnumMember(Value = "conv2d")] Conv2D,
        [EnumMember(Value = "conv3d")] Conv3D,
        [EnumMember(Value = "separableconv1d")] SeparableConv1D,
        [EnumMember(Value = "separableconv2d")] SeparableConv2D,

        // Pooling
        [EnumMember(Value = "maxpooling1d")] MaxPooling1D,
        [EnumMember(Value = "maxpooling2d")] MaxPooling2D,
        [EnumMember(Value = "maxpooling3d")] MaxPooling3D,
        [EnumMember(Value = "averagepooling1d")] AveragePooling1D,
        [EnumMember(Value = "averagepooling2d")] AveragePooling2D,
        [EnumMember(Value = "averagepooling3d")] AveragePooling3D,

        // Normalization
        [EnumMember(Value = "dropout")] Dropout,
        [EnumMember(Value = "batchnormalization")] BatchNormalization,

        // Transformation
        [EnumMember(Value = "flatten")] Flatten,
        [EnumMember(Value = "reshape")] Reshape,
        [EnumMember(Value = "upsampling1d")] UpSampling1D,
        [EnumMember(Value = "upsampling2d")] UpSampling2D,
        [EnumMember(Value = "upsampling3d")] UpSampling3D,
        [EnumMember(Value = "zeropadding1d")] ZeroPadding1D,
        [EnumMember(Value = "zeropadding2d")] ZeroPadding2D,
        [EnumMember(Value = "zeropadding3d")] ZeroPadding3D,

        // RNN
        [EnumMember(Value = "lstm")] LSTM,
        [EnumMember(Value = "simplernn")] SimpleRNN,

        // Embedding
        [EnumMember(Value = "embedding")] Embedding
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum InputType
    {
        [EnumMember(Value = "mnist")] MNIST,
        [EnumMember(Value = "cifar10")] CIFAR10,
        [EnumMember(Value = "cifar100")] CIFAR100,
        [EnumMember(Value = "fashionmnist")] FashionMNIST,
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