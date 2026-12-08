// using UnityEngine;
// using System.Collections;
// using System.Collections.Generic;
// public class DeclareActions : TurnSystem
// {
    
//     private IEnumerator DeclareActionsCoroutine()
//     {
//        for(int i = 0 ; i< _actors.Count;i++ )
//         {
//             _selectionManager.SelectActor(_initiativeOrder.Last.Value.Key); // Select the actor with the highest initiative
//             Actor actor = _selectionManager.SelectedActor; 
//             _thisTurn = new Turn(); // Create a new Turn object for the current actor

//             if(actor.isHero)
//             {
//                 _uiManager.ToggleCommandPanel();
//                 _playerTurn = true;
//                 yield return new WaitUnit(ActionSelected()); // Wait for the player to select an action
//                 _uiManager.ToggleCommandPanel();
//             }
//             else
//             {
//                 //Ai will run from here on
//                 yield return new WaitForSeconds(1.5f); // Wait for 1 second before the AI takes its turn
//                 Feat feat = new Feat(0,FeatActionType.Panic);
//                 LogFeat(feat); 

//             }
//             Round.AddFirst(_thisTurn);
//             var current = _initiativeOrder.Last;
//             _initiativeOrder.RemoveLast();
//             _initiativeOrder.AddFirst(current); // Move the actor to the end of the initiative order


//         }

//         bool ActionSelected()
//         {
//             return _thisTurn.actionList.Count == _actionCount; // Check if the player has selected the required number of actions
//         }
//     }
// }
