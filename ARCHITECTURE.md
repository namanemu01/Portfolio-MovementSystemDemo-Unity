# 任务链路

移动、攻击、相机结构见 [AGENTS](AGENTS.md)。[SpawnPoint](Assets/Scripts/Quests/SpawnPoint.cs) 生成并登记敌人。[QuestManager](Assets/Scripts/Quests/QuestManager.cs) 从 CurrentQuest 读目标，响应死亡、限制计数、切到 Completed，广播 OnQuestCompleted。Start 自动进入进行中，未来接取流程必须协调这个入口与 AcceptQuest 的 NotStarted 前置条件。

UIManager 及四个面板属规划，见 [续接原文](任务系统进度.md)。
