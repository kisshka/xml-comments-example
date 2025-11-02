namespace XmlCommentsExample.classes
{

    class InvalidValueException : ApplicationException
    {
        public InvalidValueException(string message) : base(message) { }
    }

    /// <summary>
    /// Класс для работы с банковскими счетами.
    /// </summary>
    public class BankAccount
    {
        /// <summary>
        /// Ни к селу ни к городу конечно, но список времен года
        /// </summary>
        public enum Season
        {
            /// <summary>
            /// Весна
            /// </summary>
            Spring,

            /// <summary>
            /// Лето
            /// </summary>
            Summer,

            /// <summary>
            /// Осень
            /// </summary>
            Autumn,

            /// <summary>
            /// Зима
            /// </summary>
            Winter
        }

        /// <summary>
        /// Баланс на счете.
        /// </summary>
        private decimal balance;

        /// <summary>
        /// Конструктор для создания нового банковского счета с начальным балансом.
        /// </summary>
        /// <param name="initialBalance">Начальный баланс.</param>
        public BankAccount(decimal initialBalance)
        {
            balance = initialBalance;
        }
        /// <summary>
        /// Метод для добавления суммы на счет.
        /// </summary>
        /// <param name="amount">Сумма для добавления.</param>
        public void Deposit(decimal amount)
        {
            balance += amount;
        }
        /// <summary>
        /// Метод для снятия суммы со счета.
        /// </summary>
        /// <param name="amount">Сумма для снятия.</param>
        /// <exception cref="InvalidOperationException">Выбрасывается, если на счете недостаточно средств.</exception>
        public void Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                throw new InvalidOperationException("Недостаточно средств на счете.");
            }
            balance -= amount;
        }

        /// <summary>
        /// Метод для перевода средств на другой счет
        /// </summary>
        /// <param name="amount">Сумма для перевода.</param>
        /// <param name="receiver">Получатель средств</param>
        /// <example> 
        /// Пример использования метода
        /// <code>
        /// BankAccount bankAccount = new BankAccount(balance);
        ///BankAccount bankAccount2 = new BankAccount(balance);
        ///bankAccount.Deposit(312);
        ///bankAccount.Transfer(310, bankAccount2);
        /// </code>
        /// </example>
        /// <exception cref="InvalidOperationException">Выбрасывается, если на счете недостаточно средств.</exception>
        /// <exception cref="InvalidValueException">Выбрасывается, если указана неверная сумма пеервода</exception>
        /// <remarks>Классный метод рекомендую использовать</remarks>
        public void Transfer(decimal amount, BankAccount receiver)
        {
            if (amount > balance)
            {
                throw new InvalidOperationException("Недостаточно средств на счете.");
            }
            if (amount <= 0)
            {
                throw new InvalidValueException("Неверная сумма перевода");
            }
            balance -= amount;

            receiver.Deposit(amount);
        }

        /// <summary>
        /// Получение текущего баланса.
        /// </summary>
        /// <returns>Текущий баланс на счете.</returns>
        public decimal GetBalance()
        {
            return balance;
        }
    }
}
