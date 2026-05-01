using UnityEngine;

public class RigidbodyJointBinder : MonoBehaviour
{
    // インスペクターから手のコントローラー（Rigidbody付）を指定
    public Rigidbody controllerRigidbody;

    private ConfigurableJoint joint;
    private bool isConnected;

    private void Start()
    {
        joint = GetComponent<ConfigurableJoint>();
        // 最初は重力を切って待機（吹き飛び防止）
        GetComponent<Rigidbody>().useGravity = false;
    }

    private void Update()
    {
        if (isConnected) return;

        // コントローラーがトラッキングされ、有効な位置に移動したかチェック
        // (0,0,0)から動いていればトラッキング開始とみなす（簡易判定）
        if (controllerRigidbody.gameObject.activeInHierarchy &&
            controllerRigidbody.transform.position != Vector3.zero)
        {
            ConnectToController();
        }
    }

    private void ConnectToController()
    {
        // 1. スティックをコントローラーの現在位置へワープさせる
        // これをしないと、離れた場所から引き寄せる力が強すぎて吹き飛ぶ
        transform.position = controllerRigidbody.transform.position;
        transform.rotation = controllerRigidbody.transform.rotation;

        // 2. ジョイントを設定
        joint.connectedBody = controllerRigidbody;
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = new Vector3(0, 1.26f, 0.2f); // XR Origin のカメラ位置付近に接続 

        // 3. 物理演算を再開
        GetComponent<Rigidbody>().useGravity = true;
        isConnected = true;

        Debug.Log("スティックをコントローラーに物理接続");
    }
}