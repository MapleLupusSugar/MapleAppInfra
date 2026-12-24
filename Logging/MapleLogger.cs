using Microsoft.Extensions.Logging;

namespace MapleAppInfra.Logging;

/// <summary>
/// 独自ロガークラス
/// </summary>
/// <typeparam name="T">呼び出し元のクラス</typeparam>
/// <param name="definitions">ログ定義辞書</param>
/// <param name="defaultLogger">純正ロガーインターフェース</param>
public class MapleLogger<T>(IReadOnlyDictionary<int, LogDefinition> definitions, ILogger<T> defaultLogger) : IMapleLogger<T>
{
    /// <summary>
    /// ログ定義用辞書
    /// </summary>
    private readonly IReadOnlyDictionary<int, LogDefinition> _definitions = definitions;

    /// <summary>
    /// 純正のロガー君
    /// </summary>
    private readonly ILogger _defaultLogger = defaultLogger;

    // WriteLog 自身の異常は再帰呼び出しを避けるため、辞書を介さず直接出力する。
    internal const string UNDEFINED_EVENT_ID = "未定義のログです。EventId:{RequestedEventId}";
    internal const string ARGUMENT_COUNT_MISMATCH =
        "ログの引数の数が一致しません。EventId:{RequestedEventId} Expected:{Expected} Actual:{Actual}";

    /// <inheritdoc/>
    public void WriteLog(Exception? exception, int eventId, params object?[] args)
    {
        //IDに合致するログを取り出す。
        bool isValidEventId = _definitions.TryGetValue(eventId,out var definition);
        //定義されていないログは出せないよ！というログを出す
        if (!isValidEventId || definition is null)
        {
            _defaultLogger.LogWarning(exception, UNDEFINED_EVENT_ID, eventId);
            return;
        }

        //ログレベルが環境で有効になっていないなら出さない
        if (!_defaultLogger.IsEnabled(definition.Level))
        {
            return;
        }

        args ??= [null];
        //引数の数が必要な引数の数と一致しないならあかんわな！
        if(args.Length != definition.ArgumentCount)
        {
            _defaultLogger.LogWarning(exception,
                ARGUMENT_COUNT_MISMATCH,
                eventId, definition.ArgumentCount, args.Length);
            return;
        }

        // イベントIDで辞書を引くため、解析時にはテンプレートが定数と判定されない。
        // 定義した固定文のみを使い、外部入力は引数として渡すため、この呼び出しに限り CA2254 を抑制する。
#pragma warning disable CA2254
        _defaultLogger.Log(definition.Level, new EventId(eventId), exception, definition.Message, args);
#pragma warning restore CA2254
    }
}