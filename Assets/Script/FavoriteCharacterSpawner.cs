using UnityEngine;

public class FavoriteCharacterSpawner : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private Transform spawnRoot;
    [SerializeField] private float modelYOffset = 0f;

    private GameObject currentModel;

    private void Start()
    {
        SpawnFavoriteCharacter();
    }

    public void SpawnFavoriteCharacter()
    {
        string favoriteId = FavoriteCharacterService.GetFavorite();
        if (string.IsNullOrEmpty(favoriteId))
        {
            Debug.Log("お気に入りキャラが未設定です");
            return;
        }

        if (spawnRoot == null)
        {
            Debug.LogWarning("spawnRoot が未設定です");
            return;
        }

        if (currentModel != null)
            Destroy(currentModel);

        string path = $"Charactors/3D/{favoriteId}";
        GameObject prefab = Resources.Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogWarning($"Prefabが見つかりません: {path}");
            return;
        }

        currentModel = Instantiate(prefab, spawnRoot, false);
        currentModel.tag = "Player";

        Vector3 p = currentModel.transform.localPosition;
        p.y += modelYOffset;
        currentModel.transform.localPosition = p;

        CharacterAnimationHelper.PlayIdle(currentModel);

        if (currentModel.GetComponent<PlayerCollisionReward>() == null)
            currentModel.AddComponent<PlayerCollisionReward>();
    }

    private void OnDestroy()
    {
        if (currentModel != null)
            Destroy(currentModel);
    }
}