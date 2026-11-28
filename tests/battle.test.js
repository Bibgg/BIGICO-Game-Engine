import test from "node:test"; import assert from "node:assert/strict"; import {createBattleState,startBattle,awardPoint,nextTurn,formatTime} from "../src/battle.js";
test("new battle waits with zero scores",()=>{const s=createBattleState();assert.equal(s.status,"waiting");assert.deepEqual(s.scores,{1:0,2:0});});
test("starting activates player one",()=>assert.equal(startBattle(createBattleState()).activePlayer,1));
test("points only count in an active battle",()=>{assert.equal(awardPoint(createBattleState()).scores[1],0);assert.equal(awardPoint(startBattle(createBattleState())).scores[1],1);});
test("turns alternate and rounds advance",()=>{let s=startBattle(createBattleState());s=nextTurn(s);assert.equal(s.activePlayer,2);s=nextTurn(s);assert.equal(s.round,2);assert.equal(s.activePlayer,1);});
test("final round ends after player two",()=>{let s=startBattle(createBattleState(1));s=nextTurn(s);s=nextTurn(s);assert.equal(s.status,"finished");});
test("timer clamps negative values",()=>{assert.equal(formatTime(30),"00:30");assert.equal(formatTime(-3),"00:00");});