namespace MapleAppInfra.Logging;

/// <summary>
/// 独自ロガー用インターフェース
/// </summary>
/// <typeparam name="T">呼び出し元のクラス</typeparam>
public interface IMapleLogger<T>
{
    /// <summary>イベントIDに対応するログを出力する。引数はテンプレートの出現順に渡す。</summary>
    public void WriteLog(int eventId, params object?[] args)
        => WriteLog(null, eventId, args);
    
    /// <summary>イベントIDに対応するログを出力する。引数はテンプレートの出現順に渡す。例外情報が欲しいとき用</summary>
    public void WriteLog(Exception? exception, int eventId, params object?[] args);
}