using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public int StartTime = 20;
    public int Timer = 20;
    public TMP_Text TimerText;
    private float countdown = 1f;

    private bool isWinPageVisible = false;
    public int WinPageTimer = 5;
    private float WinPageCountdown = 1f;

    public int Balance = 10000;
    public TMP_Text BalanceText;

    private int[] slots = new int[12];
    private int[] previousSlots = new int[12];
    public TMP_Text[] SlotTexts = new TMP_Text[12];

    public int chipSelected;
    public int chipValue = 0;
    public int TotalBet;
    public TMP_Text TotalBetText;

    public int WinBet;
    public TMP_Text[] WinBetText;
    private int[] activeBetSlots = new int[12];

    private int[] lastBetSlots = new int[12];

    public GameObject WinPage;
    private int winner;
    public int WinBonus;

    public bool IsSpinning;
    public GameObject[] SlotImages1 = new GameObject[12];
    public GameObject[] SlotImages2 = new GameObject[12];
    public GameObject[] SlotImages3 = new GameObject[12];

    public GameObject[] WinImage1 = new GameObject[12];
    public GameObject[] WinImage2 = new GameObject[12];
    public GameObject[] WinImage3 = new GameObject[12];

    private bool isClearMode = false;
    private bool buttonsEnabled = true;

    public GameObject[] HistoryImages = new GameObject[12];
    public Sprite[] SlotSprites = new Sprite[12];

    public AudioSource SpinWheelAudio;
    public AudioSource PlaceBetAudio;
    public AudioSource ChipAudio;
    public AudioSource WinAudio;
    public AudioSource ClearAudio;
    public AudioSource DoubleAudio;
    public AudioSource NoMoreBets;
    public AudioSource UWonAudio;
    public AudioSource GeneralAudio;

    public void Start()
    {
    }
    public void Update()
    {
        if (!WinPage.activeSelf)
        {
            StartTimer();
        }

        UpdateBalanceText();

        if (isWinPageVisible)
        {
            WinPageCountdown -= Time.deltaTime;
        }
    }

    void StartTimer()
    {
        if (Timer <= 0) return;
        countdown -= Time.deltaTime;
        if (countdown <= 0f)
        {
            Timer--;

            if (Timer == 10 && buttonsEnabled)
            {
                NoMoreBets.Play();
                buttonsEnabled = false;
                WinBet = 0;
                Wheel();
                foreach (TMP_Text text in WinBetText)
                    text.text = WinBet.ToString();
            }

            if (Timer == 0)
            {
                Winner();
            }
            if (Timer < 0) Timer = 0;
            TimerText.text = "00:" + Timer.ToString("00");
            countdown = 1f;
        }
    }

    void UpdateBalanceText()
    {
        BalanceText.text = Balance.ToString();
    }

    void UpdateTotalBetText()
    {
        TotalBetText.text = TotalBet.ToString();
    }

    public void UpdateWinText()
    {
        foreach (TMP_Text text in WinBetText)
        {
            if (text != null)
                text.text = WinBet.ToString();
        }
    }

    public void SelectChip(int chipValue)
    {
        ChipAudio.Play();
        chipSelected = chipValue;
    }

    public void PlaceBetOnSlot(int slotIndex)
    {
        PlaceBetAudio.Play();
        if (!buttonsEnabled) return;
        if (slotIndex < 0 || slotIndex >= slots.Length) return;

        if (isClearMode)
        {
            ClearSlot(slotIndex);
            isClearMode = false;
            return;
        }

        activeBetSlots[slotIndex] += chipSelected;
        slots[slotIndex] = activeBetSlots[slotIndex];

        Balance -= chipSelected;
        TotalBet += chipSelected;

        UpdateBalanceText();
        UpdateTotalBetText();
        SlotTexts[slotIndex].text = slots[slotIndex].ToString();
    }

    public void Clear()
    {
        ClearAudio.Play();
        if (!buttonsEnabled) return;

        Balance += TotalBet;
        TotalBet = 0;

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = 0;
            SlotTexts[i].text = "0";
        }

        UpdateBalanceText();
        UpdateTotalBetText();
    }

    public void Bet()
    {
        
        if (!buttonsEnabled) return;

        for (int i = 0; i < slots.Length; i++)
        {
            previousSlots[i] = slots[i];
            lastBetSlots[i] = slots[i];
            activeBetSlots[i] = slots[i];
            slots[i] = activeBetSlots[i];
            SlotTexts[i].text = "0";
        }

        TotalBet = 0;
        UpdateTotalBetText();
    }
    public void Repeat()
    {
        DoubleAudio.Play();
        if (!buttonsEnabled) return;

        int totalRestore = 0;
        for (int i = 0; i < lastBetSlots.Length; i++)
            totalRestore += lastBetSlots[i];

        if (Balance >= totalRestore)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = lastBetSlots[i];
                activeBetSlots[i] = lastBetSlots[i];
                SlotTexts[i].text = slots[i].ToString();
            }

            TotalBet = totalRestore;
            Balance -= totalRestore;

            UpdateTotalBetText();
            UpdateBalanceText();
        }
    }
    public void Double()
    {
        DoubleAudio.Play();
        if (!buttonsEnabled) return;

        int additional = TotalBet;
        if (Balance >= additional)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] *= 2;
                SlotTexts[i].text = slots[i].ToString();
            }

            TotalBet *= 2;
            Balance -= additional;

            UpdateTotalBetText();
            UpdateBalanceText();
        }
    }
    public void Row1()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 0, 1, 2, 3 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Row2()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 4, 5, 6, 7, };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Row3()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 8, 9, 10, 11 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Col1()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 0, 4, 8 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Col2()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 1, 5, 9 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Col3()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 2, 6, 10 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Col4()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 3, 7, 11 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Red()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 0, 1, 4, 5, 8, 9 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Black()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 2, 3, 6, 7, 10, 11 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Odd()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 0, 2, 4, 6, 8, 10 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Even()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        int[] rowSlots = { 1, 3, 5, 7, 9, 11 };
        foreach (int slot in rowSlots)
        {
            slots[slot] += chipSelected;
            SlotTexts[slot].text = slots[slot].ToString();
        }

        Balance -= chipSelected * rowSlots.Length;
        TotalBet += chipSelected * rowSlots.Length;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void ActivateClearMode() => isClearMode = true;

    public void ClearSlot(int slotIndex)
    {
        ClearAudio.Play();
        if (slotIndex < 0 || slotIndex >= slots.Length) return;

        Balance += slots[slotIndex];
        TotalBet -= slots[slotIndex];

        slots[slotIndex] = 0;
        SlotTexts[slotIndex].text = "0";

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void RandomBet()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        if (Balance < chipSelected * 2) return;

        int first = Random.Range(0, slots.Length);
        int second;
        do
        {
            second = Random.Range(0, slots.Length);
        } while (second == first);

        slots[first] += chipSelected;
        slots[second] += chipSelected;

        SlotTexts[first].text = slots[first].ToString();
        SlotTexts[second].text = slots[second].ToString();

        Balance -= chipSelected * 2;
        TotalBet += chipSelected * 2;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void RandomBet4()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        if (Balance < chipSelected * 4) return;

        int first = Random.Range(0, slots.Length);
        int second = Random.Range(0, slots.Length);
        int third = Random.Range(0, slots.Length);
        int fourth = Random.Range(0, slots.Length);
        //do
        //{
        //    second = Random.Range(0, slots.Length);
        //} while (second == first);

        slots[first] += chipSelected;
        slots[second] += chipSelected;
        slots[third] += chipSelected;
        slots[fourth] += chipSelected;

        SlotTexts[first].text = slots[first].ToString();
        SlotTexts[second].text = slots[second].ToString();
        SlotTexts[third].text = slots[third].ToString();
        SlotTexts[fourth].text = slots[fourth].ToString();

        Balance -= chipSelected * 4;
        TotalBet += chipSelected * 4;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void RandomBet8()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        if (Balance < chipSelected * 8) return;

        int first = Random.Range(0, slots.Length);
        int second = Random.Range(0, slots.Length);
        int third = Random.Range(0, slots.Length);
        int fourth = Random.Range(0, slots.Length);
        int fifth = Random.Range(0, slots.Length);
        int sixth = Random.Range(0, slots.Length);
        int seventh = Random.Range(0, slots.Length);
        int eigth = Random.Range(0, slots.Length);
        //do
        //{
        //    second = Random.Range(0, slots.Length);
        //} while (second == first);

        slots[first] += chipSelected;
        slots[second] += chipSelected;
        slots[third] += chipSelected;
        slots[fourth] += chipSelected;
        slots[fifth] += chipSelected;
        slots[sixth] += chipSelected;
        slots[seventh] += chipSelected;
        slots[eigth] += chipSelected;

        SlotTexts[first].text = slots[first].ToString();
        SlotTexts[second].text = slots[second].ToString();
        SlotTexts[third].text = slots[third].ToString();
        SlotTexts[fourth].text = slots[fourth].ToString();
        SlotTexts[fifth].text = slots[fifth].ToString();
        SlotTexts[sixth].text = slots[sixth].ToString();
        SlotTexts[seventh].text = slots[seventh].ToString();
        SlotTexts[eigth].text = slots[eigth].ToString();

        Balance -= chipSelected * 8;
        TotalBet += chipSelected * 8;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void RandomBet10()
    {
        GeneralAudio.Play();
        if (!buttonsEnabled) return;
        if (Balance < chipSelected * 10) return;

        int first = Random.Range(0, slots.Length);
        int second = Random.Range(0, slots.Length);
        int third = Random.Range(0, slots.Length);
        int fourth = Random.Range(0, slots.Length);
        int fifth = Random.Range(0, slots.Length);
        int sixth = Random.Range(0, slots.Length);
        int seventh = Random.Range(0, slots.Length);
        int eigth = Random.Range(0, slots.Length);
        int ninth = Random.Range(0, slots.Length);
        int tenth = Random.Range(0, slots.Length);
        //do
        //{
        //    second = Random.Range(0, slots.Length);
        //} while (second == first);

        slots[first] += chipSelected;
        slots[second] += chipSelected;
        slots[third] += chipSelected;
        slots[fourth] += chipSelected;
        slots[fifth] += chipSelected;
        slots[sixth] += chipSelected;
        slots[seventh] += chipSelected;
        slots[eigth] += chipSelected;
        slots[ninth] += chipSelected;
        slots[tenth] += chipSelected;

        SlotTexts[first].text = slots[first].ToString();
        SlotTexts[second].text = slots[second].ToString();
        SlotTexts[third].text = slots[third].ToString();
        SlotTexts[fourth].text = slots[fourth].ToString();
        SlotTexts[fifth].text = slots[fifth].ToString();
        SlotTexts[sixth].text = slots[sixth].ToString();
        SlotTexts[seventh].text = slots[seventh].ToString();
        SlotTexts[eigth].text = slots[eigth].ToString();
        SlotTexts[ninth].text = slots[ninth].ToString();
        SlotTexts[tenth].text = slots[tenth].ToString();

        Balance -= chipSelected * 10;
        TotalBet += chipSelected * 10;

        UpdateBalanceText();
        UpdateTotalBetText();
    }
    public void Winner()
    {
        winner = Random.Range(0, slots.Length);
        WinBonus = Random.Range(0, slots.Length);
        Debug.Log("Winner Index: " + winner + " | Bet on Winner: " + activeBetSlots[winner]);

        if (activeBetSlots[winner] > 0)
        {
            if(WinBonus == 0)
            {
                WinBet = activeBetSlots[winner] * 1;
            }
            else if (WinBonus == 1)
            {
                WinBet = activeBetSlots[winner] * 2;
            }
            else if(WinBonus == 2)
            {
                WinBet = activeBetSlots[winner] * 3;
            }
            else if(WinBonus == 3)
            {
                WinBet = activeBetSlots[winner] * 4;
            }
            else if (WinBonus == 4)
            {
                WinBet = activeBetSlots[winner] * 5;
            }
            else if (WinBonus == 5)
            {
                WinBet = activeBetSlots[winner] * 6;
            }
            else if (WinBonus == 6)
            {
                WinBet = activeBetSlots[winner] * 7;
            }
            else if (WinBonus == 7)
            {
                WinBet = activeBetSlots[winner] * 8;
            }
            else if (WinBonus == 8)
            {
                WinBet = activeBetSlots[winner] * 9;
            }
            else if (WinBonus == 9)
            {
                WinBet = activeBetSlots[winner] * 10;
            }
            else if (WinBonus == 10)
            {
                WinBet = activeBetSlots[winner] * 11;
            }
            else if (WinBonus == 11)
            {
                WinBet = activeBetSlots[winner] * 1;
            }
            //WinBet = activeBetSlots[winner] * WinBonus;
            WinAudio.Play();
            UWonAudio.Play();
            UpdateWinText();
            Balance += WinBet;
            BalanceText.text = Balance.ToString();

            WinPage.SetActive(true);
            isWinPageVisible = true;
            WinPageCountdown = 5f;
        }
        else
        {
            WinBet = 0;
            UpdateWinText();

            isWinPageVisible = false;
            WinPage.SetActive(false);
        }

        WinImage();
        UpdateHistory();
        StartCoroutine(ResetAfterWinPage());
    }

    private IEnumerator ResetAfterWinPage()
    {
        yield return new WaitForSeconds(5f);

        WinPage.SetActive(false);
        isWinPageVisible = false;

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = 0;
            activeBetSlots[i] = 0;
            previousSlots[i] = 0;
            SlotTexts[i].text = "0";
        }

        Timer = StartTime;
        buttonsEnabled = true;
    }

    public void Wheel()
    {
        StartCoroutine(SpinWheel1());
        StartCoroutine(SpinWheel2());
        StartCoroutine(SpinWheel3());
    }

    private IEnumerator SpinWheel1()
    {
        SpinWheelAudio.Play();
        IsSpinning = true;
        int index = 0;

        for (int i = 0; i < 12; i++)
        {
            SlotImages1[i].SetActive(false);
        }
        while (Timer > 0)
        {
            SlotImages1[index].SetActive(true);
            yield return new WaitForSeconds(0.1f);
            SlotImages1[index].SetActive(false);
            index = (index + 1) % SlotImages1.Length;
        }

        SlotImages1[winner].SetActive(true);
        IsSpinning = false;
    }

    private IEnumerator SpinWheel2()
    {
        IsSpinning = true;
        int index = 0;

        for (int i = 0; i < 12; i++)
        {
            SlotImages2[i].SetActive(false);
        }
        while (Timer > 0)
        {
            SlotImages2[index].SetActive(true);
            yield return new WaitForSeconds(0.1f);
            SlotImages2[index].SetActive(false);
            index = (index + 1) % SlotImages2.Length;
        }

        SlotImages2[winner].SetActive(true);
        IsSpinning = false;
    }

    private IEnumerator SpinWheel3()
    {
        IsSpinning = true;
        int index = 0;

        for (int i = 0; i < 12; i++)
        {
            SlotImages3[i].SetActive(false);
        }
        while (Timer > 0)
        {
            SlotImages3[index].SetActive(true);
            yield return new WaitForSeconds(0.1f);
            SlotImages3[index].SetActive(false);
            index = (index + 1) % SlotImages3.Length;
        }
        while (Timer == 10)
        {
            SlotImages3[WinBonus].SetActive(false);
        }

        SlotImages3[WinBonus].SetActive(true);
        IsSpinning = false;
    }
    public void WinImage()
    {
        for (int i = 0; i < 12; i++)
        {
            WinImage1[i].SetActive(false);
            WinImage2[i].SetActive(false);
            WinImage3[i].SetActive(false);
        }
        WinImage1[winner].SetActive(true);
        WinImage2[winner].SetActive(true);
        WinImage3[WinBonus].SetActive(true);
    }
    public void UpdateHistory()
    {
        for (int i = HistoryImages.Length - 1; i > 0; i--)
        {
            HistoryImages[i].GetComponent<UnityEngine.UI.Image>().sprite =
                HistoryImages[i - 1].GetComponent<UnityEngine.UI.Image>().sprite;
        }

        HistoryImages[0].GetComponent<UnityEngine.UI.Image>().sprite = SlotSprites[winner];
    }
}