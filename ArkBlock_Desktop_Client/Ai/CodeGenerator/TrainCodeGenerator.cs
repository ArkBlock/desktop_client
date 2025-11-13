//epochs,batch_size,validation split + Socket Callback 추가
using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.CodeGenerator
{
    internal class TrainCodeGenerator
    {
        public static string GenerateKerasTrain(FitConfig fit, InputConfig input)
        {
            var code = new StringBuilder();

            // 데이터 로딩
            code.AppendLine(GenerateKerasDataLoading(input));
            code.AppendLine();

            // 소켓 연결 코드 추가
            code.AppendLine("# Socket communication setup");
            code.AppendLine("import socket");
            code.AppendLine("import json");
            code.AppendLine("import sys");
            code.AppendLine();
            code.AppendLine("port = int(sys.argv[1]) if len(sys.argv) > 1 else 9999");
            code.AppendLine("sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)");
            code.AppendLine("try:");
            code.AppendLine("    sock.connect(('127.0.0.1', port))");
            code.AppendLine("    print(f'Connected to training monitor on port {port}')");
            code.AppendLine("except Exception as e:");
            code.AppendLine("    print(f'Failed to connect to monitor: {e}')");
            code.AppendLine("    sock = None");
            code.AppendLine();

            // Callback 클래스 정의
            code.AppendLine("# Custom callback for progress reporting");
            code.AppendLine("class ProgressCallback(tf.keras.callbacks.Callback):");
            code.AppendLine("    def on_epoch_begin(self, epoch, logs=None):");
            code.AppendLine("        if sock:");
            code.AppendLine("            data = {");
            code.AppendLine("                'type': 'epoch_start',");
            code.AppendLine("                'epoch': epoch + 1,");
            code.AppendLine("                'total_epochs': self.params['epochs']");
            code.AppendLine("            }");
            code.AppendLine("            try:");
            code.AppendLine("                sock.send((json.dumps(data) + '\\n').encode())");
            code.AppendLine("            except: pass");
            code.AppendLine();
            code.AppendLine("    def on_epoch_end(self, epoch, logs=None):");
            code.AppendLine("        if sock:");
            code.AppendLine("            data = {");
            code.AppendLine("                'type': 'epoch_end',");
            code.AppendLine("                'epoch': epoch + 1,");
            code.AppendLine("                'loss': float(logs.get('loss', 0)),");
            code.AppendLine("                'accuracy': float(logs.get('accuracy', 0)) * 100");
            code.AppendLine("            }");
            code.AppendLine("            try:");
            code.AppendLine("                sock.send((json.dumps(data) + '\\n').encode())");
            code.AppendLine("            except: pass");
            code.AppendLine();

            // 모델 학습
            code.AppendLine("# Train model");
            code.AppendLine($"history = model.fit(");
            code.AppendLine($"    x_train, y_train,");
            code.AppendLine($"    epochs={fit.epochs},");
            code.AppendLine($"    batch_size={fit.batch_size},");
            code.AppendLine($"    validation_data=(x_test, y_test),");
            code.AppendLine($"    callbacks=[ProgressCallback()],");
            code.AppendLine($"    verbose=1");
            code.AppendLine($")");
            code.AppendLine();

            // 완료 메시지 전송
            code.AppendLine("# Send completion message");
            code.AppendLine("if sock:");
            code.AppendLine("    try:");
            code.AppendLine("        sock.send((json.dumps({'type': 'complete'}) + '\\n').encode())");
            code.AppendLine("        sock.close()");
            code.AppendLine("    except: pass");
            code.AppendLine();

            // 평가
            code.AppendLine($"test_loss, test_acc = model.evaluate(x_test, y_test, verbose=2)");
            code.AppendLine($"print(f'Test accuracy: {{test_acc}}')");

            return code.ToString();
        }

        private static string GenerateKerasDataLoading(InputConfig input)
        {
            var code = new StringBuilder();

            switch (input.type)
            {
                case InputType.MNIST:
                    code.AppendLine("# Load MNIST dataset");
                    code.AppendLine("(x_train, y_train), (x_test, y_test) = tf.keras.datasets.mnist.load_data()");
                    code.AppendLine("x_train, x_test = x_train / 255.0, x_test / 255.0");
                    code.AppendLine("x_train = x_train.reshape(-1, 28, 28, 1)");
                    code.AppendLine("x_test = x_test.reshape(-1, 28, 28, 1)");
                    break;

                case InputType.CIFAR10:
                    code.AppendLine("# Load CIFAR-10 dataset");
                    code.AppendLine("(x_train, y_train), (x_test, y_test) = tf.keras.datasets.cifar10.load_data()");
                    code.AppendLine("x_train, x_test = x_train / 255.0, x_test / 255.0");
                    break;

                case InputType.Custom:
                    code.AppendLine("# Load custom dataset");
                    code.AppendLine("# TODO: Implement custom data loading");
                    code.AppendLine("# x_train, y_train = load_custom_data()");
                    code.AppendLine("# x_test, y_test = load_custom_test_data()");
                    break;
            }

            return code.ToString();
        }

        public static string GeneratePyTorchTrain(FitConfig fit, InputConfig input)
        {
            var code = new StringBuilder();

            // 데이터 로딩
            code.AppendLine(GeneratePyTorchDataLoading(input, fit.batch_size));
            code.AppendLine();

            // 소켓 연결 코드
            code.AppendLine("# Socket communication setup");
            code.AppendLine("import socket");
            code.AppendLine("import json");
            code.AppendLine("import sys");
            code.AppendLine();
            code.AppendLine("port = int(sys.argv[1]) if len(sys.argv) > 1 else 9999");
            code.AppendLine("sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)");
            code.AppendLine("try:");
            code.AppendLine("    sock.connect(('127.0.0.1', port))");
            code.AppendLine("    print(f'Connected to training monitor on port {port}')");
            code.AppendLine("except Exception as e:");
            code.AppendLine("    print(f'Failed to connect to monitor: {e}')");
            code.AppendLine("    sock = None");
            code.AppendLine();

            // Progress 전송 함수
            code.AppendLine("def send_progress(data):");
            code.AppendLine("    if sock:");
            code.AppendLine("        try:");
            code.AppendLine("            sock.send((json.dumps(data) + '\\n').encode())");
            code.AppendLine("        except: pass");
            code.AppendLine();

            // 학습 루프
            code.AppendLine("# Training loop");
            code.AppendLine($"num_epochs = {fit.epochs}");
            code.AppendLine("device = torch.device('cuda' if torch.cuda.is_available() else 'cpu')");
            code.AppendLine("model.to(device)");
            code.AppendLine();
            code.AppendLine("for epoch in range(num_epochs):");

            // Epoch 시작 전송
            code.AppendLine("    send_progress({'type': 'epoch_start', 'epoch': epoch+1, 'total_epochs': num_epochs})");
            code.AppendLine();

            code.AppendLine("    model.train()");
            code.AppendLine("    running_loss = 0.0");
            code.AppendLine("    correct = 0");
            code.AppendLine("    total = 0");
            code.AppendLine();
            code.AppendLine("    for batch_idx, (data, target) in enumerate(train_loader):");
            code.AppendLine("        data, target = data.to(device), target.to(device)");
            code.AppendLine();
            code.AppendLine("        optimizer.zero_grad()");
            code.AppendLine("        output = model(data)");
            code.AppendLine("        loss = criterion(output, target)");
            code.AppendLine("        loss.backward()");
            code.AppendLine("        optimizer.step()");
            code.AppendLine();
            code.AppendLine("        running_loss += loss.item()");
            code.AppendLine("        _, predicted = torch.max(output.data, 1)");
            code.AppendLine("        total += target.size(0)");
            code.AppendLine("        correct += (predicted == target).sum().item()");
            code.AppendLine();
            code.AppendLine("    epoch_loss = running_loss / len(train_loader)");
            code.AppendLine("    epoch_acc = 100 * correct / total");

            // Epoch 종료 전송
            code.AppendLine("    send_progress({'type': 'epoch_end', 'epoch': epoch+1, 'loss': epoch_loss, 'accuracy': epoch_acc})");
            code.AppendLine();

            code.AppendLine("    print(f'Epoch [{epoch+1}/{num_epochs}], Loss: {epoch_loss:.4f}, Accuracy: {epoch_acc:.2f}%')");
            code.AppendLine();
            code.AppendLine("    # Validation");
            code.AppendLine("    model.eval()");
            code.AppendLine("    val_loss = 0.0");
            code.AppendLine("    val_correct = 0");
            code.AppendLine("    val_total = 0");
            code.AppendLine();
            code.AppendLine("    with torch.no_grad():");
            code.AppendLine("        for data, target in test_loader:");
            code.AppendLine("            data, target = data.to(device), target.to(device)");
            code.AppendLine("            output = model(data)");
            code.AppendLine("            loss = criterion(output, target)");
            code.AppendLine("            val_loss += loss.item()");
            code.AppendLine("            _, predicted = torch.max(output.data, 1)");
            code.AppendLine("            val_total += target.size(0)");
            code.AppendLine("            val_correct += (predicted == target).sum().item()");
            code.AppendLine();
            code.AppendLine("    val_loss = val_loss / len(test_loader)");
            code.AppendLine("    val_acc = 100 * val_correct / val_total");
            code.AppendLine("    print(f'Validation Loss: {val_loss:.4f}, Validation Accuracy: {val_acc:.2f}%')");
            code.AppendLine("    print('-' * 60)");
            code.AppendLine();

            // 완료 전송
            code.AppendLine("# Send completion message");
            code.AppendLine("send_progress({'type': 'complete'})");
            code.AppendLine("if sock:");
            code.AppendLine("    sock.close()");

            return code.ToString();
        }

        private static string GeneratePyTorchDataLoading(InputConfig input, int batchSize)
        {
            var code = new StringBuilder();

            code.AppendLine("# Data loading");
            code.AppendLine("from torch.utils.data import DataLoader");
            code.AppendLine("from torchvision import datasets, transforms");
            code.AppendLine();

            switch (input.type)
            {
                case InputType.MNIST:
                    code.AppendLine("transform = transforms.Compose([");
                    code.AppendLine("    transforms.ToTensor(),");
                    code.AppendLine("    transforms.Normalize((0.5,), (0.5,))");
                    code.AppendLine("])");
                    code.AppendLine();
                    code.AppendLine("train_dataset = datasets.MNIST(root='./data', train=True, download=True, transform=transform)");
                    code.AppendLine("test_dataset = datasets.MNIST(root='./data', train=False, download=True, transform=transform)");
                    break;

                case InputType.CIFAR10:
                    code.AppendLine("transform = transforms.Compose([");
                    code.AppendLine("    transforms.ToTensor(),");
                    code.AppendLine("    transforms.Normalize((0.5, 0.5, 0.5), (0.5, 0.5, 0.5))");
                    code.AppendLine("])");
                    code.AppendLine();
                    code.AppendLine("train_dataset = datasets.CIFAR10(root='./data', train=True, download=True, transform=transform)");
                    code.AppendLine("test_dataset = datasets.CIFAR10(root='./data', train=False, download=True, transform=transform)");
                    break;

                case InputType.Custom:
                    code.AppendLine("# TODO: Implement custom dataset loading");
                    code.AppendLine("# train_dataset = CustomDataset(...)");
                    code.AppendLine("# test_dataset = CustomDataset(...)");
                    break;
            }

            code.AppendLine();
            code.AppendLine($"train_loader = DataLoader(train_dataset, batch_size={batchSize}, shuffle=True)");
            code.AppendLine($"test_loader = DataLoader(test_dataset, batch_size={batchSize}, shuffle=False)");

            return code.ToString();
        }
    }
}