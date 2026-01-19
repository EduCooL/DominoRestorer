using System.Diagnostics;

namespace DominoRestorer.Services
{
    public class PythonRunner
    {
        public async Task<(string Output, string Error)> ExecuteCodeAsync(string code, string inputData)
        {
            // Создаем временный файл для скрипта
            string fileName = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.py");
            await File.WriteAllTextAsync(fileName, code);

            var startInfo = new ProcessStartInfo
            {
                FileName = "python",
                Arguments = $"\"{fileName}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = startInfo };

            try
            {
                process.Start();

                // 1. Отправляем входные данные (inputData) в стандартный поток ввода
                if (!string.IsNullOrEmpty(inputData))
                {
                    await process.StandardInput.WriteAsync(inputData);
                    await process.StandardInput.FlushAsync();
                }
                process.StandardInput.Close();

                // 2. Читаем результат
                string output = await process.StandardOutput.ReadToEndAsync();
                string error = await process.StandardError.ReadToEndAsync();

                // 3. Ждем завершения с таймаутом (5 секунд)
                // Используем Task.Run для WaitForExit, чтобы не блокировать поток
                bool exited = process.WaitForExit(5000);

                if (!exited)
                {
                    process.Kill();
                    return ("", "Ошибка: Превышено время ожидания (Timeout)");
                }

                return (output.Trim(), error.Trim());
            }
            catch (Exception ex)
            {
                return ("", $"Ошибка запуска: {ex.Message}");
            }
            finally
            {
                // Удаляем временный файл в любом случае
                if (File.Exists(fileName)) File.Delete(fileName);
            }
        }
    }
}