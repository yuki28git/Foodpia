using UnityEngine;

public class PlayerCollisionReward : MonoBehaviour
{
    [SerializeField] private int reward = 1000;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // コイン取得
        if (hit.collider.CompareTag("RewardSphere"))
        {
            MoneyDisplayScript.money += reward;
            var moneyDisp = FindFirstObjectByType<MoneyDisplayScript>(FindObjectsInactive.Include);
            if (moneyDisp != null) moneyDisp.RefreshMoney();
            Destroy(hit.collider.gameObject);
            return;
        }

        // 箱を押す
        Rigidbody rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic) return;

        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
        rb.AddForce(pushDir * 3.5f, ForceMode.Impulse);
    }
}