using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using UnityEngine;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;

public class ContractQualificator
{
    public RoomDecider decider;
    public ContractQualificator(RoomDecider decider)
    {
        this.decider = decider;
    }
    RoomContract chosenContract;

    public RoomContract.Step[] contractSteps;
    public List<List<RoomDefinition>> qualifiedRooms = new List<List<RoomDefinition>>();
    public List<int> roomsPerStep = new List<int>();
    public int contractDepth;

    public bool ChooseNewContract()
    {

        Shuffler.Shuffle(decider.possibleContracts, decider.random);
        List<RoomContract> orderedByChance = (List<RoomContract>)decider.possibleContracts.Where(x => Math.Abs(decider.Difficulty - x.ExpectedDifficulty) <= 2).OrderBy(x => x.SpawnChance).ToList();

        for (int i = 0; i < orderedByChance.Count(); i++)
        {
            var contract = orderedByChance[i];

            float val = UnityEngine.Random.Range(0, 100);
            float chance = contract.SpawnChance * 100;

            Debug.Log($"spawn chance {chance}, random val generated {val}, diff {contract.ExpectedDifficulty}, cosntact try {i}, selected: {val < chance}" );

            if(val < chance || i == orderedByChance.Count() - 1)
            {
                if (Math.Abs(decider.Difficulty - contract.ExpectedDifficulty) <= 2)
                {
                    chosenContract = contract;
                    contractSteps = chosenContract.steps;
                    contractDepth = 0;
                    decider.contractFinished = false;
                    chosenContract.GetAverageContractDifficulty();
                    break;
                }
            }
        }

        if(chosenContract == null)
        {
            return false;
        }
        return CreateAllQualifiedRooms();
    }
    public bool CreateAllQualifiedRooms()
    {
        for(int i = 0; i < contractSteps.Length; i++)
        {
            RoomContract.Step criteria = contractSteps[i];

            List<RoomDefinition> possibleRooms = new List<RoomDefinition>();

            foreach(var room in decider.Rooms)
            {

                if(DefinitionQualified(room, criteria))
                {
                    possibleRooms.Add(room);
                }
                
            }

            if(possibleRooms.Count == 0)
            {
                Debug.LogWarning("NO CANDIDATE IN THE CONTRACT FOUND");
            }

            Shuffler.Shuffle(possibleRooms, decider.random);

            qualifiedRooms.Add(possibleRooms);

        }

        if(qualifiedRooms.Count == contractSteps.Length)
        {
            foreach(RoomContract.Step step in contractSteps)
            {
                roomsPerStep.Add(step.getRealCount());
            }
            return true;

        } else
        {
            
            return false;
        }
    }

    public bool DefinitionQualified(RoomDefinition definition, RoomContract.Step criteria)
    {
        if(criteria.requiredTag == "") //checkujem zdali nema byt special
        {
            if(definition.tags.Length >= 1) //nechceme davat klasicke mistnosti jako neklasicke
            {
                return false;
            }

            if(definition.difficulty >= criteria.minimumDifficulty && definition.difficulty <= criteria.maximumDifficulty)
            {
                return true;
            }
                
        } else
        {
            if (definition.tags.Contains(criteria.requiredTag)) // je special?
            {
                if(definition.difficulty >= criteria.minimumDifficulty && definition.difficulty <= criteria.maximumDifficulty || criteria.maximumDifficulty == 0)
                {
                    return true;
                }
            } 
        }

        return false;
    }
}
