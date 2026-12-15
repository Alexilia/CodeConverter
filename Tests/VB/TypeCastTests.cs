using System.Threading.Tasks;
using ICSharpCode.CodeConverter.Tests.TestRunners;
using Xunit;

namespace ICSharpCode.CodeConverter.Tests.VB;

public class TypeCastTests : ConverterTestBase
{
    [Fact]
    public async Task CastObjectToIntegerAsync()
    {
        // The leading and trailing newlines check that surrounding trivia is selected as part of this (in the comments auto-testing)
        await TestConversionCSharpToVisualBasicAsync(
            @"
void Test()
{
    object o = 5;
    int i = (int) o;
}
", @"
Private Sub Test()
    Dim o As Object = 5
    Dim i As Integer = o
End Sub
");
    }

    [Fact]
    public async Task CastObjectToStringAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test()
{
    object o = ""Test"";
    string s = (string) o;
}", @"Private Sub Test()
    Dim o As Object = ""Test""
    Dim s = CStr(o)
End Sub");
    }

    [Fact]
    public async Task CastObjectToGenericListAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test()
{
    object o = new System.Collections.Generic.List<int>();
    System.Collections.Generic.List<int> l = (System.Collections.Generic.List<int>) o;
}", @"Private Sub Test()
    Dim o As Object = New List(Of Integer)()
    Dim l = CType(o, List(Of Integer))
End Sub");
    }

    [Fact]
    public async Task TryCastObjectToIntegerAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test()
{
    object o = 5;
    System.Nullable<int> i = o as int?;
}", @"Private Sub Test()
    Dim o As Object = 5
    Dim i As Integer? = o
End Sub");
    }

    [Fact]
    public async Task TryCastObjectToGenericListAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test()
{
    object o = new System.Collections.Generic.List<int>();
    System.Collections.Generic.List<int> l = o as System.Collections.Generic.List<int>;
}", @"Private Sub Test()
    Dim o As Object = New List(Of Integer)()
    Dim l As List(Of Integer) = TryCast(o, List(Of Integer))
End Sub");
    }

    [Fact]
    public async Task TryCastObjectToGenericTypeAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"T Test<T>() where T : class {
    return this as T;
}
",
            @"Private Function Test(Of T As Class)() As T
    Return TryCast(Me, T)
End Function
");
    }

    [Fact]
    public async Task CastConstantNumberToLongAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test()
{
    object o = 5L;
}", @"Private Sub Test()
    Dim o As Object = 5L
End Sub");
    }

    [Fact]
    public async Task CastConstantNumberToFloatAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test()
{
    object o = 5.0f;
}", @"Private Sub Test()
    Dim o As Object = 5.0F
End Sub");
    }

    [Fact]
    public async Task CastConstantNumberToDecimalAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test()
{
    object o = 5.0m;
}", @"Private Sub Test()
    Dim o As Object = 5.0D
End Sub");
    }

    [Fact]
    public async Task CastConstantNumberToCharacterAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test() {
    char CR = (char)0xD;
}",
            @"Private Sub Test()
    Dim CR = Microsoft.VisualBasic.ChrW(&HD)
End Sub", conversionOptions: EmptyNamespaceOptionStrictOff);
    }
    [Fact]
    public async Task CastCharacterToNumberAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test() {
    byte a = (byte)'A';
    decimal b = (byte)'B';
}",
            @"Private Sub Test()
    Dim a As Byte = Microsoft.VisualBasic.AscW(""A""c)
    Dim b As Decimal = Microsoft.VisualBasic.AscW(""B""c)
End Sub", conversionOptions: EmptyNamespaceOptionStrictOff);
    }
    [Fact(Skip = "Many code generation")]
    public async Task CastCharacterIncrementAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"void Test() {
    char a = 'A';
    a++;
}
",
            @"Private Sub Test()
    Dim a As Char = ""A""c
    a == ChrW(AscW(a) + 1)
End Sub");
    }
    [Fact]
    public async Task MethodInvocationAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class Test {
    public void TestMethod() { }
}
public class Test2 {
    public void TestMethod(object o) {
        ((Test)o).TestMethod();
    }
}",
            @"Public Class Test
    Public Sub TestMethod()
    End Sub
End Class

Public Class Test2
    Public Sub TestMethod(o As Object)
        CType(o, Test).TestMethod()
    End Sub
End Class");
    }

    [Fact]
    public async Task MethodInvocation_TryCastAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class Test {
    public void TestMethod() { }
}
public class Test2 {
    public void TestMethod(object o) {
        (o as Test).TestMethod();
    }
}",
            @"Public Class Test
    Public Sub TestMethod()
    End Sub
End Class

Public Class Test2
    Public Sub TestMethod(o As Object)
        TryCast(o, Test).TestMethod()
    End Sub
End Class");
    }

    [Fact]
    public async Task CastFractionalToInteger_TruncatesTowardsZeroAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"using System;

public partial class A
{
    public static void Main()
    {
        double foo = 0.6d;
        int bar = (int)foo;
        int baz = (int)Math.Ceiling(foo);
        Console.WriteLine(bar);
        Console.WriteLine(baz);
    }
}",
            @"Imports System

Public Partial Class A
    Public Shared Sub Main()
        Dim foo = 0.6R
        Dim bar As Integer = Math.Truncate(foo)
        Dim baz As Integer = Math.Truncate(Math.Ceiling(foo))
        Console.WriteLine(bar)
        Console.WriteLine(baz)
    End Sub
End Class");
    }

    [Fact]
    public async Task CastFractionalToInteger_TruncatedConstantAndBoxedValueAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class A
{
    const int TruncatedConstant = (int)0.6;
    void Test(double d, decimal m)
    {
        object boxed = (int)d;
        long fromDecimal = (long)m;
        object boxedConstant = (long)2.5;
    }
}",
            @"Public Class A
    Const TruncatedConstant As Integer = 0
    Private Sub Test(d As Double, m As Decimal)
        Dim boxed As Object = CInt(Math.Truncate(d))
        Dim fromDecimal As Long = Math.Truncate(m)
        Dim boxedConstant As Object = CLng(2)
    End Sub
End Class");
    }

    [Fact]
    public async Task NativeIntegerTypesAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class Test {
    private nint _signed;
    private nuint _unsigned;
    public nuint TestMethod(nint value, int i, uint u) {
        _signed = value;
        _signed = (nint)i;
        _unsigned = (nuint)u;
        return _unsigned;
    }
}",
            @"Public Class Test
    Private _signed As IntPtr
    Private _unsigned As UIntPtr
    Public Function TestMethod(value As IntPtr, i As Integer, u As UInteger) As UIntPtr
        _signed = value
        _signed = CType(i, IntPtr)
        _unsigned = CType(u, UIntPtr)
        Return _unsigned
    End Function
End Class");
    }

    [Fact]
    public async Task IntPtrArgumentAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"using System;
using System.Runtime.InteropServices;

class NativeMethods {
    [DllImport(""user32.dll"", EntryPoint = ""GetWindowLongPtr"")]
    static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
    public static long GetWindowLong(IntPtr hWnd, int nIndex) {
        return GetWindowLongPtr64(hWnd, nIndex).ToInt64();
    }
}",
            @"Imports System
Imports System.Runtime.InteropServices

Friend Class NativeMethods
    <DllImport(""user32.dll"", EntryPoint:=""GetWindowLongPtr"")>
    Private Shared Function GetWindowLongPtr64(hWnd As IntPtr, nIndex As Integer) As IntPtr
    End Function
    Public Shared Function GetWindowLong(hWnd As IntPtr, nIndex As Integer) As Long
        Return GetWindowLongPtr64(hWnd, nIndex).ToInt64()
    End Function
End Class");
    }

    [Fact]
    public async Task NativeIntegerTypeContextsAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"using System;
using System.Collections.Generic;

public class Test {
    public nint[] Array = new nint[1];
    public List<nuint> List = new List<nuint>();
    public nint? Nullable;
    public Func<nint, nuint> Convert;

    public Type TestMethod() {
        nint local = 5;
        var inferred = (nint)local;
        nint max = nint.MaxValue;
        nint zero = default(nint);
        nint none = default;
        Nullable = local;
        return typeof(nuint);
    }
}",
            @"Imports System
Imports System.Collections.Generic

Public Class Test
    Public Array As IntPtr() = New IntPtr(0) {}
    Public List As List(Of UIntPtr) = New List(Of UIntPtr)()
    Public Nullable As IntPtr?
    Public Convert As Func(Of IntPtr, UIntPtr)

    Public Function TestMethod() As Type
        Dim local As IntPtr = 5
        Dim inferred = local
        Dim max = IntPtr.MaxValue
        Dim zero As IntPtr = Nothing
        Dim none As IntPtr = Nothing
        Nullable = local
        Return GetType(UIntPtr)
    End Function
End Class");
    }

    [Fact]
    public async Task UserTypeNamedNintAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"using System;

class nint { }

class Test {
    private nint _custom = new nint();
    private IntPtr _pointer = IntPtr.Zero;
    private System.UIntPtr _unsigned = System.UIntPtr.Zero;
}",
            @"Imports System

Friend Class nint
End Class

Friend Class Test
    Private _custom As nint = New nint()
    Private _pointer As IntPtr = IntPtr.Zero
    Private _unsigned As UIntPtr = UIntPtr.Zero
End Class");
    }

    [Fact]
    public async Task NativeIntegerOperatorsAsync() {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class Test {
    public long TestMethod(nint start, nint end, nuint size, int offset, long total) {
        nint distance = end - start;
        nint next = start + offset;
        bool before = start < end;
        bool same = start == end;
        nint half = distance / 2;
        nuint doubled = size * 2;
        nint negated = -distance;
        distance += end;
        distance -= 1;
        total += start;
        return total + distance;
    }
}",
            @"Public Class Test
    Public Function TestMethod(start As IntPtr, [end] As IntPtr, size As UIntPtr, offset As Integer, total As Long) As Long
        Dim distance = CType(CLng([end]) - CLng(start), IntPtr)
        Dim [next] = start + offset
        Dim before = CLng(start) < CLng([end])
        Dim same = start = [end]
        Dim half = CType(CLng(distance) \ 2, IntPtr)
        Dim doubled = CType(CULng(size) * CULng(2), UIntPtr)
        Dim negated = CType(-CLng(distance), IntPtr)
        distance = CType(CLng(distance) + CLng([end]), IntPtr)
        distance -= 1
        total = total + CLng(start)
        Return total + CLng(distance)
    End Function
End Class");
    }

    [Fact]
    public async Task CastSelectingConstructorOverloadIsKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public enum Img { None, Info }

public class P
{
    public string V;
    public P(Img i) { V = ""img""; }
    public P(string s) { V = ""str""; }

    public static string Create(object o)
    {
        return new P((Img)o).V;
    }
}",
            @"Public Enum Img
    None
    Info
End Enum

Public Class P
    Public V As String
    Public Sub New(i As Img)
        V = ""img""
    End Sub
    Public Sub New(s As String)
        V = ""str""
    End Sub

    Public Shared Function Create(o As Object) As String
        Return New P(CType(o, Img)).V
    End Function
End Class");
    }

    [Fact]
    public async Task CastSelectingMethodOverloadIsKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public enum Img { None, Info }

public class P
{
    public static string Show(Img i) { return ""img""; }
    public static string Show(string s) { return ""str""; }

    public static string Test(object o)
    {
        return Show((Img)o);
    }
}",
            @"Public Enum Img
    None
    Info
End Enum

Public Class P
    Public Shared Function Show(i As Img) As String
        Return ""img""
    End Function
    Public Shared Function Show(s As String) As String
        Return ""str""
    End Function

    Public Shared Function Test(o As Object) As String
        Return Show(CType(o, Img))
    End Function
End Class");
    }

    [Fact]
    public async Task CastSelectingNumericConstructorOverloadIsKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class P
{
    public string V;
    public P(int i) { V = ""int""; }
    public P(long l) { V = ""long""; }

    public static string FromLong(long l) { return new P((int)l).V; }
    public static string FromInt(int i) { return new P((long)i).V; }
}",
            @"Public Class P
    Public V As String
    Public Sub New(i As Integer)
        V = ""int""
    End Sub
    Public Sub New(l As Long)
        V = ""long""
    End Sub

    Public Shared Function FromLong(l As Long) As String
        Return New P(CInt(l)).V
    End Function
    Public Shared Function FromInt(i As Integer) As String
        Return New P(CLng(i)).V
    End Function
End Class");
    }

    [Fact]
    public async Task CastNotSelectingAnOverloadIsStillRemovedAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public enum Img { None, Info }

public class S
{
    public S(int i) { }
    public static S Create(Img i) { return null; }
    public static S CreateFrom(object o) { return Create((Img)o); }
    public static S CreateNumbered(long l) { return new S((int)l); }
}",
            @"Public Enum Img
    None
    Info
End Enum

Public Class S
    Public Sub New(i As Integer)
    End Sub
    Public Shared Function Create(i As Img) As S
        Return Nothing
    End Function
    Public Shared Function CreateFrom(o As Object) As S
        Return Create(o)
    End Function
    Public Shared Function CreateNumbered(l As Long) As S
        Return New S(l)
    End Function
End Class");
    }

    [Fact]
    public async Task CastWithinConstructorArgumentSelectingOverloadIsKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class P
{
    public P(int i) { }
    public P(long l) { }

    public static P Conditional(bool b, long l) { return new P(b ? (int)l : 0); }
    public static P Parenthesized(long l) { return new P(((int)l)); }
}",
            @"Public Class P
    Public Sub New(i As Integer)
    End Sub
    Public Sub New(l As Long)
    End Sub

    Public Shared Function Conditional(b As Boolean, l As Long) As P
        Return New P(If(b, CInt(l), 0))
    End Function
    Public Shared Function Parenthesized(l As Long) As P
        Return New P(CInt(l))
    End Function
End Class");
    }

    [Fact]
    public async Task TruncatingCastSelectingConstructorOverloadIsKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class P
{
    public P(int i) { }
    public P(double d) { }

    public static P Truncated(double d) { return new P((int)d); }
}",
            @"Public Class P
    Public Sub New(i As Integer)
    End Sub
    Public Sub New(d As Double)
    End Sub

    Public Shared Function Truncated(d As Double) As P
        Return New P(CInt(Math.Truncate(d)))
    End Function
End Class");
    }

    [Fact]
    public async Task CastInLambdaSelectingConstructorOverloadIsKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"using System;

public class P
{
    public P(Func<int> f) { }
    public P(Func<long> f) { }

    public static P Expression(long l) { return new P(() => (int)l); }
    public static P Block(long l) { return new P(() => { Console.WriteLine(l); return (int)l; }); }
}

public class Q
{
    public Q(Func<long> f) { }

    public static Q Single(int i) { return new Q(() => (long)i); }
}",
            @"Imports System

Public Class P
    Public Sub New(f As Func(Of Integer))
    End Sub
    Public Sub New(f As Func(Of Long))
    End Sub

    Public Shared Function Expression(l As Long) As P
        Return New P(Function() CInt(l))
    End Function
    Public Shared Function Block(l As Long) As P
        Return New P(Function()
                         Console.WriteLine(l)
                         Return CInt(l)
                     End Function)
    End Function
End Class

Public Class Q
    Public Sub New(f As Func(Of Long))
    End Sub

    Public Shared Function [Single](i As Integer) As Q
        Return New Q(Function() i)
    End Function
End Class");
    }

    [Fact]
    public async Task CastInConditionalAccessCallNotSelectingAnOverloadIsStillRemovedAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class C
{
    public void Show(int i) { }

    public void M(C c, object o, long l)
    {
        c?.Show((int)o);
        c?.Show((int)l);
    }
}",
            @"Public Class C
    Public Sub Show(i As Integer)
    End Sub

    Public Sub M(c As C, o As Object, l As Long)
        c?.Show(o)
        c?.Show(l)
    End Sub
End Class");
    }

    [Fact]
    public async Task CastsSelectingConstructorOverloadTogetherAreKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class P
{
    public P(int i) { }
    public P(long l) { }
    public static P Either(bool b, int x, int y) { return new P(b ? (long)x : (long)y); }
    public static P Sum(int x, int y) { return new P((long)x + (long)y); }
}

public class Q
{
    public Q(int a, int b) { }
    public Q(long a, long b) { }
    public static Q Both(int a, int b) { return new Q((long)a, (long)b); }
}

public class R
{
    public R(int a, long b, long c) { }
    public R(long a, int b, int c) { }
    public static R Mixed(long l, int a, int b) { return new R((int)l, (long)a, (long)b); }
}",
            @"Public Class P
    Public Sub New(i As Integer)
    End Sub
    Public Sub New(l As Long)
    End Sub
    Public Shared Function Either(b As Boolean, x As Integer, y As Integer) As P
        Return New P(If(b, CLng(x), CLng(y)))
    End Function
    Public Shared Function Sum(x As Integer, y As Integer) As P
        Return New P(CLng(x) + CLng(y))
    End Function
End Class

Public Class Q
    Public Sub New(a As Integer, b As Integer)
    End Sub
    Public Sub New(a As Long, b As Long)
    End Sub
    Public Shared Function Both(a As Integer, b As Integer) As Q
        Return New Q(CLng(a), CLng(b))
    End Function
End Class

Public Class R
    Public Sub New(a As Integer, b As Long, c As Long)
    End Sub
    Public Sub New(a As Long, b As Integer, c As Integer)
    End Sub
    Public Shared Function Mixed(l As Long, a As Integer, b As Integer) As R
        Return New R(CInt(l), CLng(a), CLng(b))
    End Function
End Class");
    }

    [Fact]
    public async Task CastSelectingGenericMethodTypeArgumentIsKeptAsync()
    {
        await TestConversionCSharpToVisualBasicAsync(
            @"public class G
{
    public static string Show<T>(T x) { return typeof(T).Name; }
    public static string FromLong(long l) { return Show((int)l); }
}",
            @"Public Class G
    Public Shared Function Show(Of T)(x As T) As String
        Return GetType(T).Name
    End Function
    Public Shared Function FromLong(l As Long) As String
        Return Show(CInt(l))
    End Function
End Class");
    }
}