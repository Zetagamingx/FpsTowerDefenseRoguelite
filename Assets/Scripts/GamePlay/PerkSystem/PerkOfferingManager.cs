using System.Collections.Generic;
using UnityEngine;

public class PerkOfferingManager : MonoBehaviour
{
    [SerializeField] private List<PerkData> perkDataList;
    [SerializeField] private List<GameObject> offeringCardList;
    [SerializeField] SimpleStateMachine stateMachine;

    private List<PerkData> availablePerks = new();
    private List<PerkData> currentOfferedPerks = new();

    public static PerkOfferingManager Instance;
    private void Start()
    {
        availablePerks = new List<PerkData>(perkDataList);
    }

    public void OfferPerks()
    {
        stateMachine.SetState("PerkOfferSection");

        currentOfferedPerks.Clear();

        int cardAmount = Mathf.Min(offeringCardList.Count, availablePerks.Count);

        for (int i = 0; i < cardAmount; i++)
        {
            int randomIndex = Random.Range(0, availablePerks.Count);

            PerkData selectedPerk = availablePerks[randomIndex];

            currentOfferedPerks.Add(selectedPerk);

            availablePerks.RemoveAt(randomIndex);

            GameObject currentCard = offeringCardList[i];

            Debug.Log($"Card {i} offering {selectedPerk.perkName}");

            // currentCard.GetComponent<PerkCardUI>().Setup(selectedPerk);
        }

    }

    public void SelectPerk(PerkData chosenPerk)
    {
        foreach (var perk in currentOfferedPerks)
        {
            if (perk != chosenPerk)
            {
                availablePerks.Add(perk);
            }
        }

        currentOfferedPerks.Clear();

        // Apply chosen perk here
    }
}
