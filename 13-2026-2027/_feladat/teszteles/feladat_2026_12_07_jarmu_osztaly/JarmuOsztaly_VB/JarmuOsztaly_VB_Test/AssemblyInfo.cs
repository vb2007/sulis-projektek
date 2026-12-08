// Every fixture owns its own browser instance, so fixtures can safely run side by side.
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(4)]
