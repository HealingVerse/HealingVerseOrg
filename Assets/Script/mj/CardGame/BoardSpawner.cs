using UnityEngine;
using System.Collections.Generic;

public class BoardSpawner : MonoBehaviour
{
    [Header("필수 프리팹 및 부모")]
    public GameObject cardPrefab;    // Card 프리팹
    public Transform boardRoot;      // 비우면 자기 Transform 사용

    [Header("앞면 스프라이트 덱 / 공용 뒷면")]
    public Sprite[] deck;            // 레벨1은 최소 4개, 2는 6개 이상
    public Sprite commonBack;        // 모든 카드가 공용으로 쓰는 뒷면 스프라이트

    [Header("Grid Layout")]
    public int columns = 4;          // 가로 칸 수
    public float spacingX = 0.5f;    // 가로 간격
    public float spacingY = 0.5f;    

    [Header("현재 생성된 카드 목록")]
    public List<CardController> cards = new List<CardController>();

    public void BuildGridPairs(int pairCount)
    {
        int totalCards = pairCount * 2;
        cards.Clear();


        var ids = new List<int>(totalCards);
        for (int i = 0; i < pairCount; i++) { ids.Add(i); ids.Add(i); }
        Shuffle(ids);


        Clear();
        if (!boardRoot) boardRoot = transform;

     
   int rows = Mathf.CeilToInt(totalCards / (float)columns);
        float xOff = (columns - 1) * spacingX * 0.5f;
        float yOff = (rows - 1) * spacingY * 0.5f;


        for (int idx = 0; idx < totalCards; idx++)
        {
            int r = idx / columns;   
            int c = idx % columns;   

            var go = Instantiate(cardPrefab, boardRoot);


            go.transform.localPosition = new Vector3(
                c * spacingX - xOff,    
                yOff - r * spacingY,    
                0f                      
            );
            go.transform.localRotation = Quaternion.identity;

            var cc = go.GetComponent<CardController>();
            if (cc)
            {
                cc.pairId = ids[idx];
 
                if (deck != null && deck.Length > 0)
                    cc.SetFrontSprite(deck[ids[idx] % deck.Length]);

                if (commonBack)
                    cc.SetBackSprite(commonBack);

                cards.Add(cc);
            }
        }
    }

    void Shuffle<T>(IList<T> a)
    {
        for (int i = a.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (a[i], a[j]) = (a[j], a[i]);
        }
    }

    public void Clear()
    {
        if (!boardRoot) boardRoot = transform;
        for (int i = boardRoot.childCount - 1; i >= 0; i--)
            Destroy(boardRoot.GetChild(i).gameObject);
        cards.Clear();
    }
}
