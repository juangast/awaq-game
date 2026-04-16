using System;
using System.Collections;
using UnityEngine;

public class InitialState : GameState {
    public override StateType type => StateType.Initial;
    public InitialState(GameManager gameManager) : base(gameManager){}
}