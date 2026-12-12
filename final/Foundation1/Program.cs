using System;

class Program
{
    static List<Video> _videos = new List<Video>();
    static void Main(string[] args)
    {
        PopulateVideoData();
        DisplayVideoData();
    }
    static void PopulateVideoData()
    {
        List<Comment> comments = new()
        {
            new("@FluidDynamicsNerd", "The breakdown at 11:42 showing how the automated theorem prover found the blow-up singularity condition in 3D space was genuinely breathtaking."),
            new("@ElenaRostova", "As a math grad student, it is wild to think Perelman was the only solver for over two decades, and now formal verification engines are eating through Clay Institute bounties."),
            new("@KernelPanic99", "Does anyone have a link to the Lean 4 proof repository mentioned in the description? I want to inspect the edge cases they used."),
            new("@DrMarcusVance", "Great explanation of why smooth solutions failing in contrived setups doesn't break everyday aerodynamics, even if it flips theoretical physics on its head.")
        };
        _videos.Add(new Video("How AI Finally Cracked the Navier-Stokes Millennium Problem", "Vector & Proof", 1458, comments));

        comments = new()
        {
            new("@SiliconWafer", "Dropping the thermal budget for refractory metals is massive for 3D chip stacking where high heat normally destroys the underlying transistors."),
            new("@ChemEngDaily", "I love that this started as an accidental observation with an atomic force diamond tip—classic materials science serendipity."),
            new("@NanoFabTech", "If they can scale that mechanical shear mechanism from a single diamond tip to a full wafer process, next-gen interconnects are going to look completely different."),
            new("@Toby_Builds", "The slow-motion molecular dynamics simulation at 6:15 made the grain boundary shift click immediately.")
        };
        _videos.Add(new Video("Restructuring Molybdenum at Room Temperature (No 1,800°F Furnace Needed!)", "Lattice Lab", 892, comments));

        comments = new()
        {
            new("@NeuroCoder", "Training a noninvasive interface in under an hour by aligning the decoder to existing neural manifolds instead of forcing the brain to rewire is such a smart paradigm shift."),
            new("@PixelRunner", "Imagine combining this manifold-mapping approach with portable EEG sensors once they move past real-time fMRI rigs."),
            new("@SkepticalBiologist", "Really appreciate that you included the control group data showing how quickly motor cortex plasticity adapts during the 45-minute window."),
            new("@AriaChen_MD", "Beyond gaming, this cuts down the exhausting calibration fatigue that usually causes assistive-tech patients to abandon early BCIs.")
        };
        _videos.Add(new Video("Playing Video Games With Your Mind: Inside Yale's Fast-Learning BCI", "Synaptic Frontier", 1085, comments));

        comments = new()
        {
            new("@SolarInstallerPro", "Hitting over 34% conversion without having to rip out existing silicon manufacturing lines is what actually makes this commercially viable."),
            new("@MaterialsMatter", "Rubidium and cesium compositional tuning really solved the moisture and UV degradation bottleneck that held pure perovskites back for years."),
            new("@OffGridVanLife", "More wattage per square meter is a game changer for small roofs and vehicles where surface area is always the limiting factor."),
            new("@GridScaleAnalyst", "Curious to see the 10-year field degradation curves once the first commercial batches roll off the line this year.")
        };
        _videos.Add(new Video("34% Efficiency: How Perovskite-Silicon Tandem Cells Beat the Solar Limit", "Photon & Grid", 999, comments));
    }
    static void DisplayVideoData()
    {
        int count = 1;
        foreach (Video video in _videos)
        {
            Console.Write($"{count}. ");
            video.Print();
            count++;
        }
    }
}