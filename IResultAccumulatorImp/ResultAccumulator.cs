// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.Interfaces;

namespace SharperHacks.CoreLibs.IResultAccumulatorImp;

// ResultAccumulator.
//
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

// Copyright Joseph W Donahue and Sharper Hacks LLC (US-WA)
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//   http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// SharperHacks is a trademark of Sharper Hacks LLC (US-Wa), and may not be
// applied to distributions of derivative works, without the express written
// permission of a registered officer of Sharper Hacks LLC (US-WA).
