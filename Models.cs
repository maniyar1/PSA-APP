public class Person {
	public required int PersonId {get; set;}
	public required string Name {get; set;}
	public List<Organization> Organizations {get;} = [];
}

public class Organization {
	public required int OrganizationId {get; set;}
	public required string Name {get; set;}
	public List<Person> Persons {get;} = [];
}
