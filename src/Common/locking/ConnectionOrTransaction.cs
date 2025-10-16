using System.Data;
using System.Data.Common;

namespace Common.locking
{
    internal struct ConnectionOrTransaction
    {
        private readonly object _connectionOrTransaction;

        public IDbTransaction Transaction => _connectionOrTransaction as IDbTransaction;
        public IDbConnection Connection => Transaction?.Connection ?? (_connectionOrTransaction as IDbConnection);

        public ConnectionOrTransaction(IDbConnection connection)
        {
            _connectionOrTransaction = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public ConnectionOrTransaction(IDbTransaction transaction)
        {
            _connectionOrTransaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
        }

        public static implicit operator ConnectionOrTransaction(DbTransaction transaction)
            => new ConnectionOrTransaction(transaction);

        public static implicit operator ConnectionOrTransaction(DbConnection connection)
            => new ConnectionOrTransaction(connection);
    }
}