using System;

namespace Csharp2.WebhookSenderWithLoadLimiting;

public class WebhookNotification
{
    public int IdOrder { get; }
    public string RecipientAddress { get; }
    public int ProcessingDelayMs { get; }

    public WebhookNotification(int IdOrder, string RecipientAddress, int ProcessingDelayMs)
    {
        if (IdOrder <= 0 || string.IsNullOrWhiteSpace(RecipientAddress) || ProcessingDelayMs < 0) throw new ArgumentException();

        this.IdOrder = IdOrder;
        this.RecipientAddress = RecipientAddress;
        this.ProcessingDelayMs = ProcessingDelayMs;
    }
}
