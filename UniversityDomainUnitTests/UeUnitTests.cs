using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using UniversityDomain.DataAdapters;
using UniversityDomain.DataAdapters.DataAdaptersFactory;
using UniversityDomain.Entities;
using UniversityDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversityDomain.UseCases.ParcoursUseCases.UeDansParcours;

namespace UniversityDomainUnitTests;

public class UeUnitTests
{
    [SetUp]
    public void Setup()
        {
        }
    [Test]
    public async Task AddUeDansParcoursUseCase()
        {
        long idUe = 2;
        long idParcours = 3;
        Ue ue= new Ue { Id = 2, NumeroUe = "2", Intitule = "nom2" };
        Parcours parcours = new Parcours { Id = 3, NomParcours = "Ue 3", AnneeFormation = 1 };
        parcours.UesEnseignees = null!; 
        
        // On initialise des faux repositories
        var mockUe = new Mock<IUeRepository>();
        var mockParcours = new Mock<IParcoursRepository>();
        List<Ue> ues = new List<Ue>();
        ues.Add(new Ue{Id=1});
        mockUe
            .Setup(repo=>repo.FindByConditionAsync(e=>e.Id.Equals(idUe)))
            .ReturnsAsync(ues);

        List<Parcours> parcourses = new List<Parcours>();
        parcourses.Add(parcours);
        
        List<Parcours> parcoursFinaux = new List<Parcours>();
        Parcours parcoursFinal = new Parcours{Id=3, NomParcours = "Ue 3", AnneeFormation = 1};
        parcoursFinal.UesEnseignees.Add(ue);
        parcoursFinaux.Add(parcoursFinal);
        
        mockParcours
            .Setup(repo=>repo.FindByConditionAsync(e=>e.Id.Equals(idParcours)))
            .ReturnsAsync(parcourses);
        mockParcours
            .Setup(repo => repo.AddUeAsync(idParcours, idUe))
            .ReturnsAsync(parcoursFinal);
        
        // Création d'une fausse factory qui contient les faux repositories
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto=>facto.UeRepository()).Returns(mockUe.Object);
        mockFactory.Setup(facto=>facto.ParcoursRepository()).Returns(mockParcours.Object);
        
        // Création du use case en utilisant le mock comme datasource
        AddUeDansParcoursUseCase useCase=new AddUeDansParcoursUseCase(mockFactory.Object);
        
        // Appel du use case
        var parcoursTest=await useCase.ExecuteAsync(idParcours, idUe);
        // Vérification du résultat
        Assert.That(parcoursTest.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTest.UesEnseignees, Is.Not.Null);
        Assert.That(parcoursTest.UesEnseignees.Count, Is.EqualTo(1));
        Assert.That(parcoursTest.UesEnseignees[0].Id, Is.EqualTo(idUe));
    }
}
