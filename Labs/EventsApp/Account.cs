using System.Security.Cryptography.X509Certificates;

namespace Bank ;

class Account()
{
    static decimal Balance=0;
    public void Withdrow(Decimal balance)
    {
      Decimal newbalance = Balance-balance;
      return newbalance ;
   
        
    }
}