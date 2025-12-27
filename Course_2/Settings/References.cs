using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Course_2.Settings
{
    public static class References
    {
        public static void OpenLocalHelp()
        {
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                var allNames = asm.GetManifestResourceNames();
                string htmlResourceName = allNames
                    .FirstOrDefault(n => n.EndsWith("reference.index.html", StringComparison.OrdinalIgnoreCase)
                                      || n.EndsWith("index.html", StringComparison.OrdinalIgnoreCase));

                if (string.IsNullOrEmpty(htmlResourceName))
                {
                    MessageBox.Show("HTML ресурс index.html не найден в сборке.\nПроверьте имена встроенных ресурсов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string baseFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Course_2");
                string referenceFolder = Path.Combine(baseFolder, "reference");
                Directory.CreateDirectory(referenceFolder);
                string imagesFolder = Path.Combine(referenceFolder, "image");
                Directory.CreateDirectory(imagesFolder);

                var imageResources = allNames
                    .Where(n => n.IndexOf(".reference.image.", StringComparison.OrdinalIgnoreCase) >= 0
                             || n.IndexOf(".reference.image", StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                var savedImages = new List<string>();

                foreach (var resName in imageResources)
                {
                    using (var rs = asm.GetManifestResourceStream(resName))
                    {
                        if (rs == null) continue;
                        var parts = resName.Split('.');
                        string fileName;
                        if (parts.Length >= 2)
                        {
                            fileName = parts[parts.Length - 2] + "." + parts[parts.Length - 1]; 
                        }
                        else
                        {
                            fileName = resName.Replace('.', '_');
                        }

                        string outPath = Path.Combine(imagesFolder, fileName);

                        using (var fs = File.Create(outPath))
                        {
                            rs.CopyTo(fs);
                        }

                        savedImages.Add(fileName);
                        
                    }
                }
                string htmlContent;
                using (var sHtml = asm.GetManifestResourceStream(htmlResourceName))
                {
                    if (sHtml == null)
                    {
                        MessageBox.Show("Не удалось получить поток для HTML: " + htmlResourceName, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    using (var reader = new StreamReader(sHtml, Encoding.UTF8))
                    {
                        htmlContent = reader.ReadToEnd();
                    }
                }

                htmlContent = htmlContent.Replace("\"\"", "\"");
                htmlContent = htmlContent.Replace("reference/image/", "image/");
                htmlContent = System.Text.RegularExpressions.Regex.Replace(htmlContent, "src\\s*=\\s*\"\\s+", "src=\"", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                string htmlPath = Path.Combine(referenceFolder, "index.html");
                File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
                var actualSavedImages = Directory.Exists(imagesFolder)
                    ? Directory.GetFiles(imagesFolder).Select(Path.GetFileName).ToArray()
                    : new string[0];

                string msg = $"HTML сохранён: {htmlPath}\nКартинки в: {imagesFolder}\n\nКартинки:\n{string.Join("\n", actualSavedImages)}";
                MessageBox.Show(msg, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Process.Start(new ProcessStartInfo { FileName = htmlPath, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть руководство: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Debug.WriteLine(ex.ToString());
            }
        }

        public static void OpenProgramOverview()
        {
            try
            {
                string referenceFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Course_2", "reference");
                string filePath = Path.Combine(referenceFolder, "ProgramOverview.html");
                if (File.Exists(filePath))
                {
                    Process.Start(new ProcessStartInfo { FileName = filePath, UseShellExecute = true });
                    return;
                }

                MessageBox.Show(
                    $"Файл не найден:\n{filePath}\n\nПоместите ProgramOverview.html в папку reference или используйте функцию для создания файла.",
                    "Файл не найден",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть описание программы: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
