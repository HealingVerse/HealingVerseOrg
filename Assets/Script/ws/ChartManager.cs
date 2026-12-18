using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;
using Firebase.Firestore;

public class ChartManager : MonoBehaviour
{
    public static ChartManager Instance;
    [Header("Paging")]
    public int pageSize = 3;
    private int pageIndex = 0;
    private List<PageCursor> pageStarts = new();
    private PageCursor currentFirst, currentLast;
    [Header("UI")]
    public Button prevBtn;
    public Button nextBtn;
    public TextMeshProUGUI[] dateUIs;
    public TextMeshProUGUI[] eeUIs;
    public TextMeshProUGUI[] cyUIs;
    public TextMeshProUGUI[] paUIs;
    [Header("3D Chart Object")]
    public GameObject[] eeChart;
    public GameObject[] cyChart;
    public GameObject[] paChart;
    private bool _loading;
    void Awake()
    {
        prevBtn.onClick.AddListener(OnClickPrevWrapper);
        nextBtn.onClick.AddListener(OnClickNextWrapper);
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void DrawPage(PagedSurvey ps)
    {
        if (ps == null)
        {
            Debug.Log("페이징 실패");
            return;
        }
        currentFirst = ps.prevCursor;
        currentLast = ps.nextCursor;

        for (int i = 0; i < pageSize; ++i)
        {
            if (i < ps.items.Count)
            {
                var s = ps.items[i];
                if (dateUIs != null && i < dateUIs.Length) dateUIs[i].text = UnixToLocalString(s.createdAt);
                if (eeUIs != null && i < eeUIs.Length) eeUIs[i].text = s.ee.ToString("0.00");
                if (cyUIs != null && i < cyUIs.Length) cyUIs[i].text = s.cy.ToString("0.00");
                if (paUIs != null && i < paUIs.Length) paUIs[i].text = s.pa.ToString("0.00");
                float eeHeight = (float)s.ee / 2f;
                float cyHeight = (float)s.cy / 2f;
                float paHeight = (float)s.pa / 2f;
                if (eeChart != null && i < eeChart.Length)
                {
                    eeChart[i].transform.localScale = new Vector3(0.5f, eeHeight, 0.5f);
                    eeChart[i].transform.localPosition = new Vector3(0, eeHeight / 2f, 0.6f);
                }
                if (cyChart != null && i < cyChart.Length)
                {
                    cyChart[i].transform.localScale = new Vector3(0.5f, cyHeight, 0.5f);
                    cyChart[i].transform.localPosition = new Vector3(0, cyHeight / 2f, 0);
                }
                if (paChart != null && i < paChart.Length)
                {
                    paChart[i].transform.localScale = new Vector3(0.5f, paHeight, 0.5f);
                    paChart[i].transform.localPosition = new Vector3(0, paHeight / 2f, -0.6f);
                }
            }
            else
            {
                if (dateUIs != null && i < dateUIs.Length) dateUIs[i].text = "-";
                if (eeUIs != null && i < eeUIs.Length) eeUIs[i].text = "-";
                if (cyUIs != null && i < cyUIs.Length) cyUIs[i].text = "-";
                if (paUIs != null && i < paUIs.Length) paUIs[i].text = "-";
                if (eeChart != null && i < eeChart.Length)
                {
                    eeChart[i].transform.localScale = new Vector3(0.5f, 1f, 0.5f);
                    eeChart[i].transform.localPosition = new Vector3(0, 0.5f, 0.6f);
                }
                if (cyChart != null && i < cyChart.Length)
                {
                    cyChart[i].transform.localScale = new Vector3(0.5f, 1f, 0.5f);
                    cyChart[i].transform.localPosition = new Vector3(0, 0.5f, 0);
                }
                if (paChart != null && i < paChart.Length)
                {
                    paChart[i].transform.localScale = new Vector3(0.5f, 1f, 0.5f);
                    paChart[i].transform.localPosition = new Vector3(0, 0.5f, -0.6f);
                }
            }
        }
    }

    private string UnixToLocalString(Timestamp ts)
    {
        var dt = ts.ToDateTime();
        var local = dt.ToLocalTime();
        return local.ToString("yyyy.MM.dd\nHH:mm:ss");
    }

    public async Task DrawFirstPage()
    {
        Debug.Log("첫 페이지 차트 그리기");
        var page = await UserDataLoader.Instance.GetChartData(pageSize);
        if (page == null)
        {
            Debug.LogError("페이징 실패");
            prevBtn.interactable = nextBtn.interactable = false;
            return;
        }
        DrawPage(page);

        pageStarts.Clear();
        if (page.prevCursor != null) pageStarts.Add(page.prevCursor);
        pageIndex = 0;
        nextBtn.gameObject.SetActive(true);
        prevBtn.gameObject.SetActive(true);
        prevBtn.interactable = page.hasPrev;
        nextBtn.interactable = page.hasNext;
    }

    async Task OnClickNextPage()
    {
        if (_loading || !nextBtn.interactable) return;
        _loading = true;
        try
        {
            var page = await UserDataLoader.Instance.GetChartData(pageSize, currentLast, false);
            if (page == null)
            {
                Debug.LogError("페이징 실패");
                prevBtn.interactable = nextBtn.interactable = false;
                return;
            }
            DrawPage(page);
            ++pageIndex;
            if (pageIndex >= pageStarts.Count) pageStarts.Add(page.prevCursor);
            else pageStarts[pageIndex] = page.prevCursor;
            nextBtn.interactable = page.hasNext;
            prevBtn.interactable = page.hasPrev || pageIndex > 0;
        }
        finally
        {
            _loading = false;
        }
    }
    public void OnClickNextWrapper() => _ = OnClickNextPage();
    async Task OnClickPrevPage()
    {
        if (_loading || !prevBtn.interactable) return;
        _loading = true;
        try
        {
            if (pageIndex <= 0) return;
            var page = await UserDataLoader.Instance.GetChartData(pageSize, currentFirst, true);
            if (page == null)
            {
                Debug.LogError("페이징 실패");
                prevBtn.interactable = nextBtn.interactable = false;
                return;
            }
            DrawPage(page);
            pageIndex = Mathf.Max(0, pageIndex - 1);
            nextBtn.interactable = page.hasNext;
            prevBtn.interactable = page.hasPrev || pageIndex > 0;
        }
        finally
        {
            _loading = false;
        }
    }
    public void OnClickPrevWrapper() => _ = OnClickPrevPage();
}