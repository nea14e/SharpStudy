using HelloWorld;
using HelloWorld.Trees;

var organizationTree = new Organization()
{
    Id = 1,
    Name = "Корпорация",
    Childes =
    [
        new Organization()
        {
            Id = 2,
            Name = "Орловское региональное отделение",
            Childes =
            [
                new Organization()
                {
                    Id = 4,
                    Name = "Отдел по продажам",
                    Childes = []
                },
                new Organization()
                {
                    Id = 5,
                    Name = "Научный отдел",
                    Childes = []
                }
            ]
        },
        new Organization()
        {
            Id = 3,
            Name = "Курское региональное отделение",
            Childes =
            [
                new Organization()
                {
                    Id = 6,
                    Name = "Отдел по продажам в Курске",
                    Childes =
                    [
                        new Organization()
                        {
                            Id = 7,
                            Name = "Магазин №1 в Курске"
                        }
                    ]
                }
            ]
        }
    ]
};

Console.WriteLine(organizationTree);

OrganizationTreeWalker.Apply(organizationTree, org => { Console.WriteLine($"{org.Id}: {org.Name}"); });

OrganizationTreeWalker.FillParentId(organizationTree);

Console.WriteLine("ParentId были успешно найдены");

var treeDepth = OrganizationTreeWalker.TreeDepth(organizationTree);
Console.WriteLine($"Глубина дерева равна {treeDepth}");

var combinations = CoinsComputer.GetCombinations(
    [1, 2, 5],
    10
);
foreach (var combination in combinations)
{
    Console.WriteLine("Калькулятор монеток: результат: " + string.Join(", ", combination));
}