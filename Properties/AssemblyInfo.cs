using NUnit.Framework;

// Mỗi fixture có thể chạy song song; test trong cùng fixture không chạy đồng thời.
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(4)]
