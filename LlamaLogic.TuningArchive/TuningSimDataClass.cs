namespace LlamaLogic.TuningArchive;

/// <summary>
/// Represents where the game keeps the SimData of an instance class whose every tuning has SimData
/// </summary>
/// <param name="InstanceClass">The instance class</param>
/// <param name="Group">The group of the class's SimData (the one most of it has)</param>
/// <param name="Version">The version of the class's SimData</param>
/// <param name="Count">How many tunings of the class the game has</param>
sealed record TuningSimDataClass(string InstanceClass, uint Group, SimDataVersion Version, int Count);