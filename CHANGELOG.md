* Convert the expression body of a void member as a statement, `void Add(int i) => total += i;` became `CSharpImpl.__Assign(total, i)`, losing the addition
* Call the override in a derived class when calling an inherited virtual member without a qualifier, `Show()` became `MyBase.Show()`
