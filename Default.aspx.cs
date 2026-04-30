using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Npgsql;

namespace Detecting_Data_Leaks_Using_SQL_Injection
{
    public partial class Default : System.Web.UI.Page
    {
        // Aapki 100% working connection string
        private const string ConnectionString = "Host=aws-1-ap-northeast-2.pooler.supabase.com;Database=postgres;Username=postgres.djkfbcgzktmdcmokrxop;Password=djbravo39f##;SSL Mode=Require;Trust Server Certificate=true";
        private static readonly byte[] AesKey = Encoding.UTF8.GetBytes("LevelFullHeavySecureKey123456789");

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // ==========================================
        // 1. SECURE INSERT LOGIC (Aapka pehla kaam)
        // ==========================================
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string sensitiveData = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(sensitiveData))
            {
                lblMessage.Text = "⚠️ Fields cannot be empty!";
                lblMessage.Style.Add("color", "#ff4c4c");
                return;
            }

            try
            {
                string encryptedData = EncryptString(sensitiveData, AesKey);
                string capabilityToken = Guid.NewGuid().ToString();

                using (var conn = new NpgsqlConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO secure_users (username, encrypted_data, capability_token) VALUES (@u, @e, @t)";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("u", username);
                        cmd.Parameters.AddWithValue("e", encryptedData);
                        cmd.Parameters.AddWithValue("t", capabilityToken);
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = $"✅ Data Encrypted & Uploaded!";
                lblMessage.Style.Add("color", "#66fcf1");
                txtUsername.Text = ""; txtPassword.Text = "";
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"❌ Error: {ex.Message}";
                lblMessage.Style.Add("color", "#ff4c4c");
            }
        }

        // ==========================================
        // 2. VULNERABLE SEARCH (Hacker Attack yahan hoga)
        // ==========================================
        protected void btnVulnSearch_Click(object sender, EventArgs e)
        {
            string userInput = txtVulnSearch.Text;
            divVulnOutput.InnerHtml = "";

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    // RAW CONCATENATION - Yahan SQL Injection kaam karegi!
                    string query = "SELECT username, encrypted_data FROM secure_users WHERE username = '" + userInput + "'";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        bool hasData = false;
                        divVulnOutput.InnerHtml += $"<span style='color: #ff4c4c; font-size:11px;'>Query: {query}</span><br/><br/>";

                        while (reader.Read())
                        {
                            hasData = true;
                            divVulnOutput.InnerHtml += $"User: <b>{reader["username"]}</b><br/>Hash: {reader["encrypted_data"].ToString().Substring(0, 15)}...<br/><hr style='border-color:#333;'/>";
                        }

                        if (!hasData) divVulnOutput.InnerHtml += "No user found.";
                        else divVulnOutput.InnerHtml = "<span style='color: #ff4c4c; font-weight:bold;'>⚠️ MASSIVE DATA LEAK!</span><br/><br/>" + divVulnOutput.InnerHtml;
                    }
                }
                catch (Exception ex)
                {
                    divVulnOutput.InnerHtml = $"<span style='color: red;'>Database Error: {ex.Message}</span>";
                }
            }
        }

        // ==========================================
        // 3. SECURE SEARCH (CodeAlpha Defense)
        // ==========================================
        protected void btnSecureSearch_Click(object sender, EventArgs e)
        {
            string userInput = txtSecureSearch.Text;
            divSecureOutput.InnerHtml = "";

            // Threat Detection
            if (Regex.IsMatch(userInput, @"([';]+|(--)+|\b(OR|AND|SELECT|DROP|UPDATE)\b)", RegexOptions.IgnoreCase))
            {
                divSecureOutput.InnerHtml = "<span style='color: #ff4c4c; font-weight:bold;'>⚠️ CRITICAL THREAT DETECTED!</span><br/><br/><span style='color: #66fcf1;'>Malicious SQL Injection blocked by CodeAlpha Defense System. Input sanitized.</span>";
                return;
            }

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    // PARAMETERIZED QUERY - Yahan SQL Injection fail ho jayegi
                    string query = "SELECT username, encrypted_data FROM secure_users WHERE username = @u";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("u", userInput);

                        using (var reader = cmd.ExecuteReader())
                        {
                            bool hasData = false;
                            while (reader.Read())
                            {
                                hasData = true;
                                divSecureOutput.InnerHtml += $"<span style='color:#66fcf1;'>User: <b>{reader["username"]}</b></span><br/>Hash: ************** (Hidden for security)<br/>";
                            }
                            if (!hasData) divSecureOutput.InnerHtml += "User not found in secure vault.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    divSecureOutput.InnerHtml = $"<span style='color: red;'>Error: {ex.Message}</span>";
                }
            }
        }

        // AES Encryption Helper
        private string EncryptString(string plainText, byte[] key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.GenerateIV();
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    msEncrypt.Write(aesAlg.IV, 0, aesAlg.IV.Length);
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }
    }
}