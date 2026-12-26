using System.Text.Json;
using System.Text.Json.Serialization;

namespace BadWildlife.Core;

public enum AnimalStyle { Stylized, LowPoly }
/// <summary>Beast: four legs. Bird: two legs, wings, a beak and feathers. Reptile: four legs out to the sides and a tail that continues the back. Snake: spine and nothing else. Spider: two lumps and eight legs. Fish: a spine with fins, whales included. Seal: a spine with flippers.</summary>
public enum BodyKind { Beast, Bird, Reptile, Snake, Frog, Bat, Spider, Fish, Seal, Dinosaur }
/// <summary>Pad: an elephant's round sole with toenails.</summary>
public enum FootKind { Hoof, Paw, Pad }
/// <summary>Stride: four separate beats, then a gallop. Hop: both hind feet push together. Amble: a walk at any speed, like an elephant's. Creep: a chameleon's hesitant rocking.</summary>
public enum GaitKind { Stride, Hop, Amble, Creep, Sidewind }
/// <summary>How an animal fights. None: whatever suits its body.</summary>
public enum AttackKind { None, Bite, Snap, Lash, Tongue, Threat, Swipe, Butt, Kick, Tusks, Peck, Talons, Strike, Constrict, Pounce, Slash, Stomp }

/// <summary>
/// Everything that defines an animal. Lengths are shares of the height at the withers (1 = shoulder height),
/// so changing <see cref="Size"/> never changes the shape. Angles are in degrees.
/// </summary>
public sealed class AnimalRecipe
{
    public string Name { get; set; } = "Animal";
    public string Species { get; set; } = "";
    public ulong Seed { get; set; } = 1;
    /// <summary>A name from <see cref="Varieties"/>, "Seed" to let the seed pick, or empty for the colours below.</summary>
    public string Variety { get; set; } = "";
    public BodyKind Body { get; set; }
    public AnimalStyle Style { get; set; }
    public int TriangleBudget { get; set; } = 1600;
    /// <summary>How much the seed changes the preset: 0 gives identical twins.</summary>
    public float Individuality { get; set; } = 0.35f;
    /// <summary>0 is an adult, 1 a newborn: bigger head and feet, short muzzle, no weapons.</summary>
    public float Youth { get; set; }

    // Body
    /// <summary>Height at the withers, in metres.</summary>
    public float Size { get; set; } = 1;
    /// <summary>From hip joint to shoulder joint.</summary>
    public float BodyLength { get; set; } = 0.95f;
    public float ChestDepth { get; set; } = 0.44f;
    public float ChestWidth { get; set; } = 0.30f;
    public float WaistDepth { get; set; } = 0.34f;
    public float HipHeight { get; set; } = 1.0f;
    public float HipWidth { get; set; } = 0.28f;
    public float Hump { get; set; }
    /// <summary>Positive arches the back up, negative sags it.</summary>
    public float Arch { get; set; }

    public float Udder { get; set; }
    /// <summary>Height of a camel's hump in the middle of the back.</summary>
    public float CamelHump { get; set; }
    public int CamelHumps { get; set; } = 1;

    // Legs
    /// <summary>Extra muscle on shoulders and upper forelegs.</summary>
    public float Shoulders { get; set; }
    public float LegThickness { get; set; } = 0.055f;
    public float ThighSize { get; set; } = 0.14f;
    public float WristHeight { get; set; } = 0.30f;
    public float HockHeight { get; set; } = 0.36f;
    /// <summary>How far the heel sits behind the toes. Large and low is a flat-footed animal.</summary>
    public float HockBack { get; set; } = 0.05f;
    public float HindSet { get; set; } = -0.05f;
    public float KneeBend { get; set; } = 0.35f;
    public float ElbowBend { get; set; } = 0.25f;
    public FootKind Foot { get; set; }
    public float FootSize { get; set; } = 0.05f;
    public float Claws { get; set; }
    /// <summary>Toes on a paw: 4 for a dog, 5 for a bear, and 2 broad ones for a camel.</summary>
    public int Toes { get; set; } = 4;

    // Neck and head
    public float NeckLength { get; set; } = 0.4f;
    public float NeckAngle { get; set; } = 45;
    public float NeckThickness { get; set; } = 0.12f;
    /// <summary>Makes the neck sag on its way to the head, like a camel's; negative arches it.</summary>
    public float NeckDip { get; set; }
    /// <summary>Fur around the neck.</summary>
    public float Ruff { get; set; }
    /// <summary>A ridge of bristles along the neck and shoulders.</summary>
    public float Mane { get; set; }
    /// <summary>Skull radius.</summary>
    public float HeadSize { get; set; } = 0.1f;
    /// <summary>How far the nose points below the horizon.</summary>
    public float HeadAngle { get; set; } = 25;
    public float MuzzleLength { get; set; } = 0.2f;
    public float MuzzleThickness { get; set; } = 0.055f;
    /// <summary>Nose thickness as a share of muzzle thickness.</summary>
    public float MuzzleTaper { get; set; } = 0.75f;
    /// <summary>Step between forehead and muzzle.</summary>
    public float Brow { get; set; } = 0.3f;
    public float Cheeks { get; set; } = 0.3f;
    /// <summary>A flat disc for a nose.</summary>
    public float Snout { get; set; }
    /// <summary>Two openings on a soft muzzle instead of a dog's nose.</summary>
    public float Nostrils { get; set; }
    /// <summary>Length of a goat's beard.</summary>
    public float Beard { get; set; }
    public float EyeSize { get; set; } = 0.018f;
    /// <summary>Shape of the pupil in a pale eye: 1 an upright slit like a cat's, 0 round, -1 a flat bar like a goat's.</summary>
    public float Pupil { get; set; }
    /// <summary>0 looks sideways like prey, 1 looks ahead like a hunter.</summary>
    public float EyesForward { get; set; } = 0.5f;

    /// <summary>Length of an elephant's trunk; 0 for none.</summary>
    public float TrunkLength { get; set; }
    /// <summary>Radius where the trunk leaves the face.</summary>
    public float TrunkThickness { get; set; } = 0.085f;
    /// <summary>A high forehead.</summary>
    public float HeadDome { get; set; }

    // Ears and tail
    /// <summary>Height of an elephant's flat ears, which replace the usual ones. <see cref="EarRoundness"/> goes from an Asian elephant's to an African one's.</summary>
    public float EarFlap { get; set; }
    public float EarLength { get; set; } = 0.14f;
    public float EarWidth { get; set; } = 0.06f;
    /// <summary>0 stands straight up, 90 sticks out sideways, 150 hangs down.</summary>
    public float EarSplay { get; set; } = 30;
    /// <summary>0 points forwards from the head's top, 90 lies back along the neck.</summary>
    public float EarTilt { get; set; } = 15;
    /// <summary>0 sits on top of the skull, 1 behind it, at the poll.</summary>
    public float EarSet { get; set; }
    /// <summary>From a dog's or horse's muzzle at 0 to a cat's at 1: two round whisker pads, a small chin and a flat nose.</summary>
    public float CatFace { get; set; }
    /// <summary>Size of dark spots, as a share of the space each has. They take the stripes' colour.</summary>
    public float Spots { get; set; }
    /// <summary>From one spot to the next.</summary>
    public float SpotSize { get; set; } = 0.12f;
    /// <summary>Keeps spots on back and flanks, like a fawn's.</summary>
    public float SpotsHigh { get; set; }
    /// <summary>A lynx's brush on the tip.</summary>
    public float EarTuft { get; set; }
    public float EarRoundness { get; set; } = 0.3f;
    public float TailLength { get; set; } = 0.3f;
    public float TailThickness { get; set; } = 0.04f;
    /// <summary>90 hangs straight down, 0 points backwards, negative stands up.</summary>
    public float TailAngle { get; set; } = 60;
    /// <summary>Degrees the tail bends upwards on its way to the tip; past 360 it is a corkscrew.</summary>
    public float TailCurl { get; set; }
    /// <summary>0 is widest at the root, 1 is a brush widest near the end.</summary>
    public float TailBrush { get; set; }

    // Fur: tufts of longer hair on cards. The regions set both how dense and how long it is there.
    /// <summary>Share of the triangle budget spent on tufts; 0 leaves them out.</summary>
    public float FurShare { get; set; } = 0.25f;
    public float FurLength { get; set; }
    /// <summary>One setting that covers any animal in fur, whatever the settings below say.</summary>
    public float Shaggy { get; set; }
    /// <summary>0 lies back along the body, 1 hangs straight down like a mammoth's.</summary>
    public float FurHang { get; set; }
    /// <summary>0 lies flat, 1 stands on end.</summary>
    public float FurLift { get; set; } = 0.35f;
    /// <summary>Neck, throat, breast and cheeks.</summary>
    public float NeckFur { get; set; }
    /// <summary>A crest along the spine, from the ears to the hips.</summary>
    public float BackFur { get; set; }
    /// <summary>A short mane that stands up along the neck, in the colour of long hair.</summary>
    public float NeckCrest { get; set; }
    public float BellyFur { get; set; }
    public float TailFur { get; set; }
    /// <summary>Where along the tail its fur begins; near 1 leaves a tassel at the end.</summary>
    public float TailFurStart { get; set; }
    /// <summary>Feathering above the feet, as on heavy horses.</summary>
    public float LegFur { get; set; }
    /// <summary>Shaggy all over, except face and lower legs.</summary>
    public float BodyFur { get; set; }

    // Wool is part of the body's shape, not hair on top of it.
    /// <summary>Thickness of a fleece on body, neck and upper legs.</summary>
    public float Wool { get; set; }
    /// <summary>Size of its lumps.</summary>
    public float WoolLumps { get; set; } = 0.13f;

    /// <summary>Wool on top of the head.</summary>
    public float WoolCap { get; set; }

    // Long hair: locks that hang down. They share the fur's triangles.
    /// <summary>A mane that falls over one side of the neck, with a forelock.</summary>
    public float ManeLength { get; set; }
    /// <summary>How full a tail of long hair is; the tail's length is the hair's length.</summary>
    public float TailHair { get; set; }
    /// <summary>Length of a lion's mane: layers of locks all around the neck, from behind the face down to the breast.</summary>
    public float LionMane { get; set; }
    /// <summary>How far the lion's mane stands off the neck all around.</summary>
    public float ManeFullness { get; set; } = 0.5f;
    /// <summary>Height of the mane above the skull.</summary>
    public float ManeCrown { get; set; } = 0.5f;
    public float ManeCheeks { get; set; } = 0.5f;
    /// <summary>How far the mane hangs down at the breast.</summary>
    public float ManeChest { get; set; } = 0.5f;
    /// <summary>0 is gold nearly everywhere, 1 dark nearly up to the face.</summary>
    public float ManeDark { get; set; } = 0.5f;
    /// <summary>Uneven clumps, lengths and colours.</summary>
    public float ManeWild { get; set; } = 0.5f;
    /// <summary>The longest hair that can swing.</summary>
    internal float SwingingHair => MathF.Max(FurLength, MathF.Max(ManeLength, LionMane) * 0.6f);

    /// <summary>How much long hair and the tail bounce after the body's movement; 0 keeps them stiff.</summary>
    public float FurSway { get; set; }

    // Weapons
    public float AntlerSize { get; set; }
    public int AntlerPoints { get; set; } = 4;
    /// <summary>Flattens antlers into a moose's shovels.</summary>
    public float AntlerPalm { get; set; }
    /// <summary>0 leans the beams back like a stag's, 1 sweeps them forwards like a white-tailed deer's.</summary>
    public float AntlerForward { get; set; }
    /// <summary>0 holds antler shovels out sideways like a moose, 1 raises them like a fallow deer.</summary>
    public float AntlerUpright { get; set; }
    public float TuskSize { get; set; }
    /// <summary>An elephant's tusks, along their curve.</summary>
    public float TuskLength { get; set; }
    /// <summary>Degrees they bend upwards on their way to the tip.</summary>
    public float TuskCurl { get; set; } = 60;
    /// <summary>Degrees they lean outwards at the root; the tips turn back in.</summary>
    public float TuskSpread { get; set; } = 14;
    /// <summary>A rhino's horn on the nose, with a smaller one behind it.</summary>
    public float NoseHorn { get; set; }
    /// <summary>Along the curve of the horn.</summary>
    public float HornLength { get; set; }
    public float HornThickness { get; set; } = 0.03f;
    /// <summary>How horns leave the head: 0 straight up, 90 sideways.</summary>
    public float HornSplay { get; set; } = 25;
    /// <summary>How far they lean back at the root.</summary>
    public float HornTilt { get; set; } = 20;
    /// <summary>Degrees they bend over backwards on their way to the tip, like a goat's or a ram's; negative bends them forwards.</summary>
    public float HornCurl { get; set; }
    /// <summary>0 for a point, 1 for a giraffe's thick knob with a dark tuft.</summary>
    public float HornKnob { get; set; }
    /// <summary>Degrees they bend upwards on their way to the tip, like a cow's.</summary>
    public float HornLift { get; set; }

    /// <summary>Up to three pairs; each further pair is smaller and sits behind the last.</summary>
    public int HornPairs { get; set; } = 1;
    /// <summary>Moves horns around the skull: -1 towards the eyes, 1 towards the neck.</summary>
    public float HornSet { get; set; }
    /// <summary>Winds ridges around the horns.</summary>
    public float HornTwist { get; set; }
    /// <summary>Length of a single horn on the forehead. It has the other horns' thickness and twist.</summary>
    public float MiddleHorn { get; set; }
    /// <summary>0 stands straight up, 90 points ahead.</summary>
    public float MiddleHornTilt { get; set; } = 10;
    /// <summary>Length of the upper eye teeth.</summary>
    public float Fangs { get; set; }

    // Back and tail end, all in the spikes' colour
    /// <summary>Height of the tallest spike along the back.</summary>
    public float SpikeSize { get; set; }
    /// <summary>Spikes per row.</summary>
    public int SpikeCount { get; set; } = 10;
    public int SpikeRows { get; set; } = 1;
    /// <summary>0 for round spikes, 1 for broad flat plates.</summary>
    public float SpikePlate { get; set; }
    /// <summary>Degrees that spikes and sail lean back.</summary>
    public float SpikeLean { get; set; } = 25;
    /// <summary>How far spikes and sail reach up the neck, and down the tail.</summary>
    public float SpikeNeck { get; set; } = 0.6f;
    public float SpikeTail { get; set; } = 0.4f;
    /// <summary>Height of a skin stretched along the back.</summary>
    public float Sail { get; set; }
    public string SpikeColor { get; set; } = "#6E5A48";
    public int Tails { get; set; } = 1;
    /// <summary>Degrees between two neighbouring tails.</summary>
    public float TailSplay { get; set; } = 28;
    public float TailClub { get; set; }
    public float TailSpikes { get; set; }
    /// <summary>A flat arrowhead at the end of the tail.</summary>
    public float TailFin { get; set; }

    // Wings of four-legged animals; birds have their own
    /// <summary>Length of one open wing; 0 for none.</summary>
    public float Wings { get; set; }
    /// <summary>From front to back edge, compared to the usual.</summary>
    public float WingsWidth { get; set; } = 1;
    /// <summary>0 for feathers, 1 for a dragon's or bat's skin between long fingers.</summary>
    public int WingsSkin { get; set; }
    public string WingsColor { get; set; } = "#D9D3C7";
    /// <summary>Ends of the feathers, or arm and fingers of a wing of skin.</summary>
    public string WingsTipColor { get; set; } = "#8C8378";
    internal bool Winged => Body == BodyKind.Beast && Wings > 0.05f;

    // Proportions, applied to everything above by AnimalParameters.Proportions
    /// <summary>Length of the front legs compared to the preset. The body keeps its size and is carried higher or lower.</summary>
    public float FrontLegs { get; set; } = 1;
    public float HindLegs { get; set; } = 1;
    /// <summary>Size of the head with all that is on it.</summary>
    public float HeadScale { get; set; } = 1;
    public float FootScale { get; set; } = 1;
    public float ClawScale { get; set; } = 1;

    // Birds
    /// <summary>How far the breast is raised, in degrees.</summary>
    public float Posture { get; set; } = 10;
    /// <summary>From a pointed beak to a duck's flat bill.</summary>
    public float Bill { get; set; }
    /// <summary>How far the upper beak curves down over the lower one, like an eagle's.</summary>
    public float Hook { get; set; }
    /// <summary>Strong toes with hooked claws, in the horn colour.</summary>
    public float Talons { get; set; }
    /// <summary>An owl's flat round face, in the muzzle colour with a rim in the stripe colour.</summary>
    public float FaceDisc { get; set; }
    /// <summary>Feathers that stand up like ears.</summary>
    public float EarTufts { get; set; }
    /// <summary>A ridge over the eyes.</summary>
    public float Frown { get; set; }
    public float Comb { get; set; }
    public float Wattles { get; set; }
    /// <summary>The flap of skin over a turkey's beak.</summary>
    public float Snood { get; set; }
    public float WingLength { get; set; } = 0.75f;
    public float WingDepth { get; set; } = 0.35f;
    /// <summary>How much longer the wing gets when it opens, as a share of its folded length.</summary>
    public float WingReach { get; set; }
    /// <summary>Angle between the outermost tail feathers.</summary>
    public float TailFan { get; set; } = 40;
    /// <summary>0 spreads the tail flat, 1 folds it into a hen's upright tent.</summary>
    public float TailTent { get; set; }
    /// <summary>Length of a rooster's arching tail feathers.</summary>
    public float Sickles { get; set; }
    public float Webbed { get; set; }
    /// <summary>How far the head's colour reaches down the neck.</summary>
    public float HeadCap { get; set; }
    public float NeckRing { get; set; }
    /// <summary>How far the neck's colour spreads over the shoulders.</summary>
    public float Hackle { get; set; }
    public float BreastPatch { get; set; }
    /// <summary>Bare skin: a patch around the eye, or at 1 the whole head and upper neck.</summary>
    public float BareFace { get; set; }
    /// <summary>Pale feather tips, in the stripe colour.</summary>
    public float Speckles { get; set; }
    public float WingTip { get; set; } = 0.4f;
    /// <summary>A bright bar across the wing.</summary>
    public float WingBar { get; set; }
    /// <summary>The head stays put while the body walks on, then catches up.</summary>
    public float HeadBob { get; set; } = 1;
    public float Waddle { get; set; } = 0.3f;
    public string HeadColor { get; set; } = "#8A5A36";
    public string NeckColor { get; set; } = "#8A5A36";
    public string BreastColor { get; set; } = "#8A5A36";
    public string WingColor { get; set; } = "#7A4C2C";
    public string WingTipColor { get; set; } = "#2B211E";
    public string WingBarColor { get; set; } = "#EFE9DD";
    public string TailColor { get; set; } = "#2B211E";
    public string BeakColor { get; set; } = "#D9A441";
    /// <summary>Above 0 a hooked beak ends in <see cref="BeakTipColor"/>.</summary>
    public float BeakTip { get; set; }
    public string BeakTipColor { get; set; } = "#2B2522";
    public string CombColor { get; set; } = "#C22A22";
    /// <summary>What the young wear instead of feathers.</summary>
    public string DownColor { get; set; } = "#F2CF5B";

    // Reptiles only. Their lengths are shares of the trunk, see Anatomy.
    /// <summary>Air under the belly.</summary>
    public float BellyClear { get; set; } = 0.12f;
    /// <summary>Length of a hind leg, from the hip to the heel.</summary>
    public float LegLength { get; set; } = 0.4f;
    /// <summary>How far to the side the feet stand.</summary>
    public float Sprawl { get; set; } = 0.55f;
    public float ToeLength { get; set; } = 1;
    /// <summary>A gecko's sticky discs at the ends of its toes.</summary>
    public float ToePads { get; set; }
    /// <summary>Width of the skull, and of the snout, relative to their height.</summary>
    public float HeadFlat { get; set; } = 1.1f;
    public float SnoutWidth { get; set; } = 1.1f;
    /// <summary>0: eyes at the sides. 1: on top of the head, to look out of the water.</summary>
    public float EyesHigh { get; set; }
    /// <summary>A chameleon's turrets.</summary>
    public float EyeBulge { get; set; }
    public float Teeth { get; set; }
    public float Dewlap { get; set; }
    public float Casque { get; set; }
    public float Frill { get; set; }
    /// <summary>A crocodile's rows of bony plates, and the comb on its tail.</summary>
    public float Scutes { get; set; }
    public int ScuteRows { get; set; } = 4;
    /// <summary>Spines scattered over the back, and a fringe of them along the flanks and behind the jaw.</summary>
    public float Thorns { get; set; }
    public float Fringe { get; set; }
    /// <summary>Width of the tail relative to its height.</summary>
    public float TailFlat { get; set; } = 1;
    public float TailFat { get; set; }
    /// <summary>How far the tongue shoots out; a short one only flicks.</summary>
    public float TongueLength { get; set; } = 0.12f;
    public bool TongueForked { get; set; }
    public string TongueColor { get; set; } = "#C4606A";
    public string MouthColor { get; set; } = "#D9938C";
    public string FrillColor { get; set; } = "#C8602E";
    /// <summary>At home in the water: legs folded back, driven by the tail.</summary>
    public bool Swims { get; set; }
    public AttackKind Attack { get; set; }

    // Snakes only. All of them are five units long, and Size is their length in metres.
    /// <summary>How tightly it lies curled up when it has nothing to do; 0 for loose bends.</summary>
    public float Coil { get; set; }
    /// <summary>How far it lifts its front off the ground.</summary>
    public float RearUp { get; set; } = 0.2f;
    /// <summary>How far to the sides it swings as it slithers, in radians, and in how many waves.</summary>
    public float Waviness { get; set; } = 0.8f;
    public float Waves { get; set; } = 2;
    /// <summary>Half the width of a cobra's open hood, and the spectacles on the back of it.</summary>
    public float Hood { get; set; }
    public float HoodMark { get; set; }
    public float BrowRidge { get; set; }
    public float Rattle { get; set; }
    /// <summary>A sea snake's tail, flat as an oar.</summary>
    public float Paddle { get; set; }
    /// <summary>Markings along the back; all take the colour of the stripes.</summary>
    public float Diamonds { get; set; }
    public float Zigzag { get; set; }
    public float Lines { get; set; }
    /// <summary>Width of a border around diamonds, bands and lines, in <see cref="EdgeColor"/>.</summary>
    public float MarkEdge { get; set; }
    public string EdgeColor { get; set; } = "#E8DDB0";

    // Frogs only, besides much that reptiles have
    /// <summary>How steeply the back rises from the hips to the shoulders, in degrees.</summary>
    public float SitUp { get; set; } = 25;
    /// <summary>From the shoulder to the wrist.</summary>
    public float Arms { get; set; } = 0.7f;
    /// <summary>A toad's bumps, and the glands behind its eyes.</summary>
    public float Warts { get; set; }
    /// <summary>Size of the bubble under the throat of a croaking frog.</summary>
    public float VocalSac { get; set; }
    /// <summary>Dark bands across the folded legs, and a dark wedge from the eye to the shoulder; both in the stripe colour.</summary>
    public float LegBars { get; set; }
    public float EyeMask { get; set; }
    public float Flank { get; set; }
    public string FlankColor { get; set; } = "#3A6FA8";

    // Bats only; their wings use the sliders of other wings too
    /// <summary>Length of the longest finger, compared to a forearm of 1.5.</summary>
    public float Fingers { get; set; } = 2.45f;
    /// <summary>How far the skin between the legs reaches, with the tail in it if there is one.</summary>
    public float TailSkin { get; set; }
    public float NoseLeaf { get; set; }
    /// <summary>The little spear in front of the ear hole.</summary>
    public float Tragus { get; set; }

    // Spiders only. Their lengths are in lengths of the front body, the stiff shell that is head and chest in one.
    public float CarapaceWidth { get; set; } = 0.8f;
    public float CarapaceHeight { get; set; } = 0.42f;
    /// <summary>0 for a head that slopes down to the front, 1 for the square one of a jumping spider.</summary>
    public float HeadHigh { get; set; } = 0.3f;
    public float AbdomenLength { get; set; } = 1.2f;
    public float AbdomenWidth { get; set; } = 0.85f;
    public float AbdomenHeight { get; set; } = 0.75f;
    public float AbdomenPoint { get; set; } = 0.3f;
    /// <summary>In degrees.</summary>
    public float AbdomenTilt { get; set; } = 5;
    public float Spinnerets { get; set; } = 0.3f;
    /// <summary>From the ground to the middle of the front body.</summary>
    public float Stance { get; set; } = 0.55f;
    /// <summary>How far the feet stand from the body, as a share of the length of the legs.</summary>
    public float LegSpread { get; set; } = 0.65f;
    /// <summary>How much the last part of a leg turns down.</summary>
    public float KneeArch { get; set; } = 1;
    public float FirstLegs { get; set; } = 1;
    public float LastLegs { get; set; } = 1;
    public float Jaws { get; set; } = 1;
    public float SpiderFangs { get; set; } = 0.6f;
    /// <summary>The two short limbs beside the jaws.</summary>
    public float Feelers { get; set; } = 0.8f;
    /// <summary>1 for the headlights of a jumping spider, -1 for the big upper pair of a wolf spider, 0 for eight small eyes.</summary>
    public float BigEyes { get; set; }
    /// <summary>The colour of the feet at the knees, like some tarantulas.</summary>
    public float Knees { get; set; }
    /// <summary>Rings at the joints in the stripe colour.</summary>
    public float LegRings { get; set; }
    public float ShellBand { get; set; }
    /// <summary>Markings of the abdomen in the stripe colour: a jagged leaf on its back, a line along it, and a widow's hourglass below.</summary>
    public float Leaf { get; set; }
    public float BackLine { get; set; }
    public float Hourglass { get; set; }
    public float PaleCross { get; set; }
    /// <summary>Polished like a black widow; the exported material gets smoother with it.</summary>
    public float Gloss { get; set; }
    /// <summary>Lets itself down on a thread.</summary>
    public bool Dangles { get; set; }

    // Fish, whales and seals only. Their bodies are two units long from the nose to where the tail fin starts, see Anatomy.
    /// <summary>Where along the body it is thickest, and where it has thinned out to the stalk of the tail: 0 at the nose, 1 at the tail.</summary>
    public float Deepest { get; set; } = 0.35f;
    public float TailFrom { get; set; } = 1;
    /// <summary>From a blunt nose at 0 to a sharp one at 1.</summary>
    public float NosePoint { get; set; } = 0.4f;
    /// <summary>The nose above or below the middle of the body, as a share of half its height.</summary>
    public float NoseHeight { get; set; }
    /// <summary>Keeps its thickness far back, like an eel.</summary>
    public float RearFull { get; set; } = 0.2f;
    /// <summary>Height of the body just before the tail fin.</summary>
    public float Stalk { get; set; } = 0.12f;
    /// <summary>How much of the body bends when it swims: only the tail at 0, all of it at 1.</summary>
    public float Wriggle { get; set; } = 0.3f;
    /// <summary>Length of the mouth; without one it stays shut for good.</summary>
    public float MouthSize { get; set; }
    /// <summary>From the tip of the nose at 0 down to the underside at 1, as a shark's.</summary>
    public float MouthLow { get; set; } = 0.2f;
    public float JawNarrow { get; set; }
    public float EyeBack { get; set; } = 0.5f;
    /// <summary>A dolphin's bulging forehead.</summary>
    public float Melon { get; set; }
    /// <summary>Half the width of a hammerhead's hammer.</summary>
    public float Hammer { get; set; }
    public float Sword { get; set; }
    /// <summary>A narwhal's.</summary>
    public float Tusk { get; set; }
    /// <summary>The feelers around a catfish's mouth.</summary>
    public float Barbels { get; set; }
    /// <summary>A light on a rod in front of the mouth.</summary>
    public float Lamp { get; set; }
    /// <summary>1 is a gill cover, more are slits.</summary>
    public int Gills { get; set; }
    public float Grooves { get; set; }
    /// <summary>How far it can blow itself up.</summary>
    public float Puff { get; set; }
    /// <summary>Height of the back fin, the length of its base, where that starts, and its shape: a blade at 0, a long fringe at 1.</summary>
    public float DorsalFin { get; set; }
    public float DorsalBase { get; set; } = 0.4f;
    public float DorsalPlace { get; set; } = 0.35f;
    public float DorsalFringe { get; set; }
    public float SecondDorsal { get; set; }
    public float AnalFin { get; set; }
    public float BellyFins { get; set; }
    public float Finlets { get; set; }
    /// <summary>Half the width of a ray with its wings; no ray if 0.</summary>
    public float Disc { get; set; }
    public float DiscFrom { get; set; } = 0.04f;
    /// <summary>Where a ray is widest: 0 in front, 1 at the rear; and how pointed its wings are there.</summary>
    public float DiscPoint { get; set; } = 0.5f;
    /// <summary>From a round disc to a manta's pointed wings.</summary>
    public float DiscSharp { get; set; }
    public float HeadFins { get; set; }
    public float SideFin { get; set; }
    public float SideFinWidth { get; set; } = 0.2f;
    public float SideFinDroop { get; set; } = 35;
    public float SideFinSweep { get; set; } = 45;
    public float TailSpan { get; set; } = 0.5f;
    public float TailFinLength { get; set; } = 0.35f;
    public float TailFork { get; set; } = 0.5f;
    /// <summary>How much longer the upper half of the tail fin is than the lower one.</summary>
    public float TailLobe { get; set; }

    // Sea reptiles: fish with four flippers, and some with a neck or a shell.
    /// <summary>Where along the body a neck ends that is thinner than the head and the trunk; no such neck if 0.</summary>
    public float SeaNeck { get; set; }
    /// <summary>Half as thick as this neck, and the height of the head in front of it.</summary>
    public float SeaNeckThickness { get; set; } = 0.06f;
    public float SeaHeadHeight { get; set; } = 0.14f;
    /// <summary>Length of the hind flippers, their width, and where they sit along the body.</summary>
    public float HindFin { get; set; }
    public float HindFinWidth { get; set; } = 0.15f;
    public float HindPlace { get; set; } = 0.62f;
    /// <summary>How much of the swimming the flippers do: 0 leaves it to the tail, 1 is flying under water with a stiff trunk.</summary>
    public float Rowing { get; set; }
    /// <summary>Teeth that stay outside when the mouth closes.</summary>
    public float TeethOut { get; set; }
    /// <summary>A turtle's horny beak with a hook.</summary>
    public float SeaBeak { get; set; }
    /// <summary>Size of the shell relative to the trunk; and from leather with ridges at 0 to separate plates at 1.</summary>
    public float Shell { get; set; }
    public float ShellPlates { get; set; } = 1;

    // Turtles on legs: reptiles with a shell, which is closed all around. Its height, width and length are those of the trunk.
    /// <summary>Height of the shell's edge between belly plate and top, and how steeply it rises from there: 0 is a pancake, 1 a helmet.</summary>
    public float ShellRim { get; set; } = 0.35f;
    public float ShellSteep { get; set; } = 0.5f;
    /// <summary>Widest behind the middle.</summary>
    public float ShellPear { get; set; }
    /// <summary>Every plate a pyramid; a ridge along the back; teeth along the rear edge; a front edge that arches up over the neck.</summary>
    public float ShellKnobs { get; set; }
    public float ShellKeel { get; set; }
    public float ShellSaw { get; set; }
    public float ShellSaddle { get; set; }
    /// <summary>Drawn in <see cref="ShellMarkColor"/>: rays on every plate, blotches, and bars along the edge.</summary>
    public float ShellStar { get; set; }
    public float ShellBlotch { get; set; }
    public float ShellEdge { get; set; }
    public string ShellMarkColor { get; set; } = "#D8B45A";
    /// <summary>How far head and legs fit into the shell; 0 for those that cannot hide.</summary>
    public float Retract { get; set; }
    /// <summary>Lays its neck under the edge of the shell sideways instead of pulling it straight in.</summary>
    public bool SideNeck { get; set; }
    /// <summary>A nose like a drinking straw.</summary>
    public float Snorkel { get; set; }
    /// <summary>A coloured patch behind the eye.</summary>
    public float CheekPatch { get; set; }
    public string CheekColor { get; set; } = "#C8352A";
    /// <summary>The tail fin lies flat and beats up and down, as a whale's.</summary>
    public bool Flukes { get; set; }
    /// <summary>Jumps out of the water.</summary>
    public bool Leaps { get; set; }
    /// <summary>Thrashes about when it is out of the water.</summary>
    public bool Flops { get; set; }
    /// <summary>How sharp the line between belly and back is: above 0 it is drawn like a marking.</summary>
    public float BellySharp { get; set; }
    /// <summary>An orca's white patch behind the eye, and the pale one behind its back fin.</summary>
    public float EyePatch { get; set; }
    public float Saddle { get; set; }
    /// <summary>How much of each fin has the colour of its edge.</summary>
    public float FinTips { get; set; }

    // Seals only, besides much that fish have
    /// <summary>Props itself up on its front flippers and walks on them, like a sea lion; at 0 it wriggles along on its belly.</summary>
    public float SealUpright { get; set; }
    public float HeadHeight { get; set; } = 0.08f;
    public float Whiskers { get; set; }
    public float NoseBag { get; set; }

    // Dinosaurs. Head, jaws, tail, plates and scales are a reptile's; legs are measured like a beast's, but from the hips.
    /// <summary>Walks on its hind legs; the forelegs are arms.</summary>
    public bool Biped { get; set; }
    /// <summary>Roundness of the belly between hips and shoulders.</summary>
    public float Barrel { get; set; } = 0.2f;
    /// <summary>Degrees the neck climbs steeper in its middle than at its ends: the S of a bird's neck.</summary>
    public float NeckBow { get; set; }
    public float ArmLength { get; set; } = 0.4f;
    public float ArmThickness { get; set; } = 0.035f;
    public int HandFingers { get; set; } = 3;
    /// <summary>Length of the claws on the hands.</summary>
    public float HandClaws { get; set; } = 0.05f;
    /// <summary>The big claw on the second toe that a raptor carries off the ground.</summary>
    public float Sickle { get; set; }
    /// <summary>Forelegs that stand wide, with the elbows out.</summary>
    public float FrontSplay { get; set; }
    /// <summary>Thickness of the forelegs as a share of the hind legs'.</summary>
    public float FrontStrength { get; set; } = 0.9f;
    /// <summary>Length of the bony shield over the neck of a horned dinosaur.</summary>
    public float Shield { get; set; }
    public float ShieldWidth { get; set; } = 1;
    /// <summary>Length of the spikes on the rim of the shield.</summary>
    public float ShieldSpikes { get; set; }
    /// <summary>Length of the hollow crest that sweeps back from the forehead.</summary>
    public float CrestTube { get; set; }
    /// <summary>Height of the two thin crests side by side on the snout.</summary>
    public float CrestPair { get; set; }
    /// <summary>How much of the snout is a horny beak, and how far it hooks down.</summary>
    public float HornBeak { get; set; }
    /// <summary>Long feathers on arms, head and tail.</summary>
    public float Plumes { get; set; }
    /// <summary>Spike instead of a thumb.</summary>
    public float ThumbSpike { get; set; }

    // Movement
    /// <summary>Whatever has a trunk raises it and trumpets.</summary>
    public bool Trumpets => Trunked && TrunkLength > 0.25f;
    internal bool Trunked => Body == BodyKind.Beast && TrunkLength > 0.05f;
    /// <summary>Hoppers, amblers and birds do not trot.</summary>
    public bool Trots => Body == BodyKind.Beast && Gait == GaitKind.Stride;
    /// <summary>Whatever is dressed as a grown rooster crows, and has a beak that opens.</summary>
    public bool Crows => Body == BodyKind.Bird && Sickles > 0.3f && Comb > 0.3f;
    /// <summary>Has wings long enough to carry it, or to look like it. Chicks do not.</summary>
    public bool Flies => Body == BodyKind.Bird ? WingLength >= 0.6f : Wings >= (Body == BodyKind.Bat ? 0.72f : 0.9f);
    public GaitKind Gait { get; set; }
    /// <summary>Longer or shorter steps; the speed follows.</summary>
    public float StrideLength { get; set; } = 1;
    /// <summary>How high the feet swing.</summary>
    public float StepHeight { get; set; } = 1;
    /// <summary>How much the back bends when running.</summary>
    public float SpineFlex { get; set; } = 0.5f;

    // Coat
    public string CoatColor { get; set; } = "#8A5A36";
    public string BackColor { get; set; } = "#6B4228";
    public string BellyColor { get; set; } = "#CDB494";
    public string LegColor { get; set; } = "#6B4A34";
    public string MuzzleColor { get; set; } = "#CDB494";
    public string TailTipColor { get; set; } = "#8A5A36";
    public string InnerEarColor { get; set; } = "#D9B8A0";
    public string NoseColor { get; set; } = "#1E1918";
    public string EyeColor { get; set; } = "#140E0B";
    public string HornColor { get; set; } = "#B79E78";
    public string HairColor { get; set; } = "#1E1715";
    /// <summary>A lion's mane next to the face; further back it takes the colour of long hair.</summary>
    public string ManeColor { get; set; } = "#A8703A";
    /// <summary>Between the colour at the face and that of long hair.</summary>
    public string ManeMiddleColor { get; set; } = "#7E4526";
    public string BlazeColor { get; set; } = "#EDE6DA";
    public string PatchColor { get; set; } = "#EFE9DD";
    public string StripeColor { get; set; } = "#1E1715";
    public string WoolColor { get; set; } = "#E4DAC6";
    public string FootColor { get; set; } = "#2A2320";
    /// <summary>How far up the sides the belly colour reaches.</summary>
    public float BellyHeight { get; set; } = 0.25f;
    /// <summary>Width of the dark stripe along the back.</summary>
    public float BackStripe { get; set; } = 0.4f;
    /// <summary>Height of the leg colour, as a share of shoulder height.</summary>
    public float SockHeight { get; set; } = 0.3f;
    /// <summary>How much of the face takes the muzzle colour.</summary>
    public float FaceMask { get; set; } = 0.4f;
    /// <summary>How far the muzzle colour reaches back from the nose, all the way round.</summary>
    public float MuzzleBand { get; set; }
    /// <summary>Share of the coat covered by big irregular patches; the seed places them.</summary>
    public float Patches { get; set; }
    public float PatchSize { get; set; } = 0.3f;
    /// <summary>Width of dark stripes, as a share of the coat.</summary>
    public float Stripes { get; set; }
    /// <summary>From one stripe to the next.</summary>
    public float StripeSize { get; set; } = 0.15f;
    /// <summary>0 for even stripes, 1 for ragged ones that break off.</summary>
    public float StripeWild { get; set; } = 0.3f;
    /// <summary>Width of a giraffe's net of pale lines; its colour and mesh are those of the patches.</summary>
    public float Net { get; set; }
    /// <summary>Long hair's colour on neck, breast and cheeks, like a lion's mane.</summary>
    public float Collar { get; set; }
    /// <summary>Width of a band around the middle, in the colour of the patches.</summary>
    public float Belt { get; set; }
    /// <summary>Width of the pale stripe down the face.</summary>
    public float Blaze { get; set; }
    /// <summary>Muzzle colour around the eyes.</summary>
    public float EyeRing { get; set; }
    /// <summary>A donkey's dark line along the back, and across it down the shoulders.</summary>
    public float Cross { get; set; }
    /// <summary>Belly colour up the front of the throat.</summary>
    public float Bib { get; set; } = 0.3f;
    /// <summary>Belly colour around the tail.</summary>
    public float RumpPatch { get; set; }
    public float TailTip { get; set; }
    public float Mottle { get; set; } = 0.15f;

    public AnimalRecipe Clone() => (AnimalRecipe)MemberwiseClone();

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

    public string ToJson() => JsonSerializer.Serialize(this, Json);
    public static AnimalRecipe FromJson(string json)
    {
        var recipe = JsonSerializer.Deserialize<AnimalRecipe>(json, Json) ?? throw new InvalidDataException("Empty recipe.");
        Varieties.Settle(recipe); // refuses unknown names now rather than later
        return recipe;
    }
}
