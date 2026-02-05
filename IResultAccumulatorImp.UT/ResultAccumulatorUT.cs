// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.Interfaces;

using SharperHacks.CoreLibs.JsonHelpers;
using SharperHacks.CoreLibs.Reflection;

using System.Diagnostics.CodeAnalysis;

namespace SharperHacks.CoreLibs.IResultAccumulatorImp.UT;

[ExcludeFromCodeCoverage]
[TestClass]
public class ResultAccumulatorUT
{
    [TestMethod]
    public void SuccessPath()
    {
        var iut1 = new ResultAccumulator();

        Console.WriteLine($"iut1: {JsonConversions.ToJsonString(iut1)}");

        Assert.AreEqual(0, iut1.ResultCount);
        Assert.AreEqual(0, iut1.ErrorCount);
        Assert.AreEqual(0, iut1.Errors.Count());
        Assert.IsTrue(iut1);

        IResultAccumulator iresult = iut1;
        Assert.IsTrue(iresult.Succeeded);

        var iut2 = new ResultAccumulator();
        iut2.AddSuccess();

        Console.WriteLine($"iut2: {JsonConversions.ToJsonString(iut2)}");

        Assert.AreEqual(1, iut2.ResultCount);
        Assert.AreEqual(0, iut2.ErrorCount);
        Assert.AreEqual(0, iut2.Errors.Count());

        iut1.Add(iut2);

        Assert.AreEqual(1, iut1.ResultCount);
        Assert.AreEqual(0, iut1.ErrorCount);
        Assert.AreEqual(0, iut1.Errors.Count());

        iut1.Reset();

        Console.WriteLine($"iut1 after reset: {JsonConversions.ToJsonString(iut1)}");

        Assert.AreEqual(0, iut1.ResultCount);
        Assert.AreEqual(0, iut1.ErrorCount);
        Assert.AreEqual(0, iut1.Errors.Count());

        iut1.Add(iut2.AddError("Coverage2"));

        Console.WriteLine($"iut1 after adding errors: {JsonConversions.ToJsonString(iut1)}");

        const string warningMsg = "Warning.";
        var resultCountBefore = iut2.ResultCount;
        iut2.AddWarning(warningMsg);

        Assert.AreEqual(resultCountBefore + 1, iut2.ResultCount);
        Assert.IsTrue(iut2.Warnings.Contains(warningMsg));
    }

    [TestMethod]
    public void FailurePath()
    {
        var errorMsg1 = "Failed1";
        var iut1 = new ResultAccumulator(errorMsg1);

        Console.WriteLine($"iut1: {JsonConversions.ToJsonString(iut1)}");

        Assert.AreEqual(1, iut1.ResultCount);
        Assert.AreEqual(1, iut1.ErrorCount);
        Assert.AreEqual(1, iut1.Errors.Count());
        Assert.IsTrue(iut1.Errors.Contains(errorMsg1));
        Assert.IsFalse(iut1);

        var errorMsg2 = "Failed2";
        var iut2 = new ResultAccumulator();
        iut2.AddError(errorMsg2);

        Console.WriteLine($"iut2: {JsonConversions.ToJsonString(iut2)}");

        iut1.Add(iut2);

        Assert.AreEqual(2, iut1.ResultCount);
        Assert.AreEqual(2, iut1.ErrorCount);
        Assert.AreEqual(2, iut1.Errors.Count());
        Assert.IsTrue(iut1.Errors.Contains(errorMsg2));

        iut1.Reset();

        Assert.AreEqual(0, iut1.ResultCount, Code.LineNumber());
        Assert.AreEqual(0, iut1.ErrorCount, Code.LineNumber());
        Assert.AreEqual(0, iut1.Errors.Count(), Code.LineNumber());

        iut1.Reset();

        Assert.AreEqual(0, iut1.ResultCount);
        Assert.AreEqual(0, iut1.ErrorCount);
        Assert.AreEqual(0, iut1.Errors.Count());
        Assert.IsTrue(iut1);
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
