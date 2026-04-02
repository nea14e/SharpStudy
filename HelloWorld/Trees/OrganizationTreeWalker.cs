namespace HelloWorld.Trees;

public static class OrganizationTreeWalker
{
    public static void Apply(Organization organization, Action<Organization> action)
    {
        action(organization);
        if (organization.Childes != null)
        {
            foreach (var child in organization.Childes)
            {
                Apply(child, action);
            }
        }
    }

    public static void FillParentId(Organization organization)
    {
        if (organization.Childes == null)
        {
            return;
        }

        foreach (var child in organization.Childes)
        {
            child.ParentId = organization.Id;
            Console.WriteLine($"Родителем для {child.Id} {child.Name} " +
                              $"является {organization.Id} {organization.Name}");
            FillParentId(child);
        }
    }

    public static int TreeDepth(Organization organization)
    {
        if (organization.Childes is null || organization.Childes.Count == 0)
        {
            return 1;
        }

        var maxBranchDepth = organization.Childes
            .Select(child => TreeDepth(child))
            .Max();
        return maxBranchDepth + 1;
    }
}