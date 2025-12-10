using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
    class BankSystem
    {
        private List<Account> bankAccounts;
        private const string FilePath = "accounts.json";

        public BankSystem()
        {
            bankAccounts = LoadAccounts();
        }   
        
        private List<Account> LoadAccounts()
        {
            if (!File.Exists(FilePath))
            {
                return new List<Account>(); // no file yet?, then create one.
            }

        string json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<Account>>(json);

        }

        private void SaveAccounts()
        {
            string json = JsonSerializer.Serialize(bankAccounts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public bool RegisterAccount(Account newAccount)
        {
            // check if username already exists
            if (bankAccounts.Any(a => a.Username == newAccount.Username))
                return false;

            bankAccounts.Add(newAccount);
            SaveAccounts();

            return true;
        }

        public Account Login(string username, string password)
        {
            string hash = Helper.HashPassword(password);

            return bankAccounts
                .FirstOrDefault(a => a.Username == username && a.CheckHash() == hash);
        }


}
