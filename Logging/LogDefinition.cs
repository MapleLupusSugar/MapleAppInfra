using Microsoft.Extensions.Logging;

namespace MapleAppInfra.Logging;

/// <summary>ログのレベルと構造化メッセージのテンプレート。</summary>
public sealed record LogDefinition(LogLevel Level, string Message)
{
    // 本プロジェクトのテンプレートでは {名前} を引数の位置に使用する。
    public int ArgumentCount { get; } = Message.Count(c => c == '{');
}
