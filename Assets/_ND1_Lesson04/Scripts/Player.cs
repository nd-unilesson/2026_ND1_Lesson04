using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤークラス
/// ------------------------------------
/// ■　実装内容
/// - マウスに追従して動く
/// </summary>
public class Player : MonoBehaviour
{
    // === 変数の宣言 === //



    /// <summary>
    /// 初期化処理
    /// </summary>
    void Start()
    {
        
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        Movement();     // 移動メソッドを実行
    }


    /// <summary>
    /// 移動メソッド
    /// </summary>
    void Movement()
    {
        // プレイヤーの座標を取得
        Vector3 aPoint = transform.position;

        // マウスの座標を取得
        Vector2 mousePosition = Mouse.current.position.value;

        // マウスの座標を三次元空間に変換
        // 変換メソッド[ 三次元座標 = Camera.main.ScreenToWorldPoint(二次元座標) ]
        Vector3 bPoint = Camera.main.ScreenToWorldPoint(mousePosition);
        bPoint.z = 0;

        // aPoint と bPoint の差を求める
        Vector3 diff = bPoint - aPoint;

        // 差を使って移動させる
        transform.Translate( diff * Time.deltaTime );
    }
}
