using System;

class Account
{
    public string FullName { get; set; }
    public double Balance { get; private set; }
    public string Username { get; private set; }

    private string PasswordHashed;
    public bool CreateAccount(string fullName, double startingBalance, string username, string hashedPassword)
    {
        if (startingBalance < 100)
        {
            return false;
        }

        FullName = fullName;
        Balance = startingBalance;
        Username = username;
        PasswordHashed = hashedPassword;

        return true;
    }

    public bool DepositFunds(double depositAmount)
    {
        if (Balance + depositAmount > 10000)
        {
            return false;
        }

        Balance += depositAmount;
        return true;

    }

    public bool WithdrawFunds(double withdrawAmount)
    {

        double balance = CheckBalance();

        if (balance <= 0)
        {
            return false;
        }
        else if ((balance - withdrawAmount) < 0)
        {
            return false;
        }
        else
        {
            Balance -= withdrawAmount;
            return true;
        }

    }

    public double CheckBalance()
    {
        return Balance;
    }

    public string CheckHash()
    {
        return PasswordHashed;
    }

}