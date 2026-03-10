using System;
using System.Threading;
using System.Threading.Tasks;

public interface IRequestQueue
{
    Task<T> Enqueue<T>(string ownerId, Func<CancellationToken, Task<T>> operation);
    void CancelOwner(string ownerId);
}

