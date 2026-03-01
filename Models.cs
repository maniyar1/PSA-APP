public class Person {
	public int PersonId {get; set;}
	public required string Name {get; set;}
	public List<Organization> Organizations {get;} = [];
}

public class Organization {
	public int OrganizationId {get; set;}
	public required string Name {get; set;}
	public List<Person> Persons {get;} = [];
}
