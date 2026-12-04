using KrnlAI.Sdk.Models;
using KrnlAI.VisualStudio.Extensibility.Core.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace KrnlAI.VisualStudio.Extensibility.Core.Chat;

/// <summary>
/// Message sink that forwards chat messages to the Krnl-AI kernel and raises
/// the assistant response for the chat UI.
/// </summary>
public sealed class KernelMessageSink : IMessageSink
{
    /// <summary>Local assistant reply used when the kernel is not connected.</summary>
    public const string OfflineReply =
        "The Krnl-AI kernel is not connected. Start the kernel or check the endpoint settings; your message was not sent.";

    /// <summary>Local assistant reply used when the kernel request fails.</summary>
    public const string FailureReply =
        "The Krnl-AI kernel request failed. Your message was not sent; check the Krnl-AI log for details.";

    private readonly IKernelClientService _kernel;
    private readonly ILogger<KernelMessageSink> _logger;

    /// <summary>Creates a new instance.</summary>
    public KernelMessageSink(IKernelClientService kernel, ILogger<KernelMessageSink>? logger = null)
    {
        _kernel = kernel;
        _logger = logger ?? NullLogger<KernelMessageSink>.Instance;
    }

    /// <summary>Raised when the kernel returns an assistant message.</summary>
    public event Action<ChatMessage>? AssistantMessageReceived;

    /// <inheritdoc/>
    public async Task SendAsync(string message, CancellationToken cancellationToken)
    {
        if (_kernel.State != ConnectionState.Connected)
        {
            _logger.LogInformation(
                "Kernel not connected; chat message logged only ({MessageLength} chars)",
                message.Length);
            RaiseAssistantMessage(OfflineReply);
            return;
        }

        try
        {
            var response = await _kernel.RunAgentAsync(message, ct: cancellationToken);
            var text = !string.IsNullOrWhiteSpace(response.Summary)
                ? response.Summary
                : response.Status ?? "completed";
            RaiseAssistantMessage(text);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Chat message send cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Agent run failed for chat message");
            RaiseAssistantMessage(FailureReply);
        }
    }

    private void RaiseAssistantMessage(string text)
        => AssistantMessageReceived?.Invoke(new ChatMessage("assistant", text));
}