using System;
using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;

    public event Action<int> TabSelected;

    [SerializeField] private bool activateOnStart;

    private int activeTab = -1;

    private void Start()
    {
        if (activateOnStart)
            ActivateTab(0, true);
        else
            SetTabHighlight(0);
    }

    public void ActivateTab(int tabNo)
    {
        ActivateTab(tabNo, true);
    }

    public void ActivateTab(int tabNo, bool showPage)
    {
        tabNo = Mathf.Clamp(tabNo, 0, pages.Length - 1);
        SetTabHighlight(tabNo);

        if (!showPage)
            return;

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null)
                pages[i].SetActive(i == tabNo);
        }

        activeTab = tabNo;
        TabSelected?.Invoke(tabNo);
    }

    public void SetTabHighlight(int tabNo)
    {
        if (tabImages == null)
            return;

        for (int i = 0; i < tabImages.Length; i++)
        {
            if (tabImages[i] != null)
                tabImages[i].color = Color.grey;
        }

        if (tabNo >= 0 && tabNo < tabImages.Length && tabImages[tabNo] != null)
            tabImages[tabNo].color = Color.white;
    }

    public int ActiveTab => activeTab;
}
