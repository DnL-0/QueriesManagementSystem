using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DSW03A1.DataAccess
{
    public class DataAccessLayer
    {
        static void Main(string[] args) { }

        private static string usersFilePath = "./users.txt";
        private static string casesFilePath = "./cases.txt";

        public List<string[]> ReadUsers()
        {
            List<string[]> users = new List<string[]>();

            try
            {
                if (!File.Exists(usersFilePath))
                    return users;

                using (StreamReader sr = new StreamReader(usersFilePath, Encoding.UTF8))
                {
                    string line;
                    bool isFirstLine = true;

                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        if (isFirstLine && line.Contains("email"))
                        {
                            isFirstLine = false;
                            continue;
                        }
                        isFirstLine = false;

                        var fields = line.Split(',');
                        if (fields.Length >= 4)
                            users.Add(fields);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return users;
        }

        public List<string[]> ReadCases()
        {
            List<string[]> cases = new List<string[]>();

            try
            {
                if (!File.Exists(casesFilePath))
                    return cases;

                using (StreamReader sr = new StreamReader(casesFilePath, Encoding.UTF8))
                {
                    string line;
                    bool isFirstLine = true;

                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        if (isFirstLine && line.Contains("caseId"))
                        {
                            isFirstLine = false;
                            continue;
                        }
                        isFirstLine = false;

                        cases.Add(line.Split(','));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return cases;
        }

        public bool WriteCases(List<string[]> cases)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(casesFilePath, false, Encoding.UTF8))
                {
                    sw.WriteLine("caseId,studentEmail,issueType,status");

                    foreach (var caseRecord in cases)
                    {
                        if (caseRecord.Length >= 4)
                            sw.WriteLine($"{caseRecord[0]},{caseRecord[1]},{caseRecord[2]},{caseRecord[3]}");
                        else if (caseRecord.Length > 0)
                        {
                            StringBuilder sb = new StringBuilder();
                            for (int i = 0; i < caseRecord.Length; i++)
                            {
                                if (i > 0) sb.Append(",");
                                sb.Append(caseRecord[i]);
                            }
                            for (int i = caseRecord.Length; i < 4; i++)
                                sb.Append(",");
                            sw.WriteLine(sb.ToString());
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public string GetNextCaseId(List<string[]> cases)
        {
            int maxId = 0;
            foreach (var caseRecord in cases)
            {
                if (caseRecord.Length > 0 && !string.IsNullOrEmpty(caseRecord[0]) && caseRecord[0].StartsWith("C"))
                {
                    if (int.TryParse(caseRecord[0].Substring(1), out int id) && id > maxId)
                        maxId = id;
                }
            }
            return $"C{(maxId + 1):D3}";
        }
    }
}