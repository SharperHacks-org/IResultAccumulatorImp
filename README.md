![SharperHacks logo](https://raw.githubusercontent.com/SharperHacks-org/Assets/main/Images/SHLLC-Logo.png)
# THIS PROJECT HAS BEEN MOVED TO [codeberg.org](https://codeberg.org/SharperHacks-org/IResultAccumulatorImp)
# THIS REPO WILL BE REMOVED.
## A dotnet result accumulator class.
## SharperHacks.CoreLibs.IResultAccumulatorImp

Implements SharperHacks.CoreLibs.Interfaces.IResultAccumulator.

Licensed under the Apache License, Version 2.0. See [LICENSE](LICENSE).

Contact: joseph@sharperhacks.org

Nuget: https://www.nuget.org/packages/SharperHacks.CoreLibs.IResultAccumulatorImp

### Targets
- net8.0
- net9.0
- net10.0

### Classes

#### ResultAccumulator
```
public sealed record ResultAccumulator : IResultAccumulator
{
    // See @IResultAccumulator.ResultCount
    public int ResultCount => _resultCount;

    // See @IResultAccumulator.ErrorCount
    public int ErrorCount => _errors is null ? 0 : _errors.Count;

    // See @IResultAccumulator.Succeeded
    public bool Succeeded => _errors is null || _errors.Count == 0;

    // See @IResultAccumulator.Errors
    public IEnumerable<string> Errors => _errors ?? new List<string>();

    // See @IResultAccumulator.Warnings
    public IEnumerable<string> Warnings => _warnings ?? new List<string>();

    // See @IResultAccumulator.Add(IResultAccumulator)
    public IResultAccumulator Add(IResultAccumulator accumulator)
    {
        _resultCount += accumulator.ResultCount;

        foreach(var msg in accumulator.Errors)
        {
            _errors ??= new List<string>();
            _errors.Add(msg);
        }

        return this;
    }

    // See @IResultAccumulator.AddError(string)
    public IResultAccumulator AddError(string message) => AddMessage(message, ref _errors);

    // See @IResultAccumulator.AddSuccess()
    public IResultAccumulator AddSuccess()
    {
        _resultCount++;

        return this;
    }

    // See @IResultAccumulator.AddWarning(string)
    public IResultAccumulator AddWarning(string message) => AddMessage(message, ref _warnings);

    // See @IResultAccumulator.Reset()
    public IResultAccumulator Reset()
    {
        _resultCount = 0;
        _errors = null;

        return this;
    }

    // Default construct instance in the Success state.
    //
    public ResultAccumulator() { }

    // Construct an instance in the failed state.
    //
    // Parameters:
    //  @errMsg An error message.
    //
    public ResultAccumulator(string errMsg) => AddError(errMsg);

    // Implicit conversion to bool.
    //
    // Paramaters:
    //  @accumulator The accumulator to evaluate.
    //
    // Returns true if @accumulator has no errors, false otherwise.
    //
    public static implicit operator bool(ResultAccumulator accumulator) => accumulator.Succeeded;

    private int _resultCount;

    // These will be lazily initialized when needed.
    private List<string>? _errors;
    private List<string>? _warnings;

    private ResultAccumulator AddMessage(string message, ref List<string>? list)
    {
        _resultCount++;
        list ??= new List<string>();
        list.Add(message);

        return this;
    }
}
```
