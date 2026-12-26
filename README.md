# BadWildlife

Game-ready animals from a recipe and a seed. Part of Bad Ideas Works, where bad ideas receive suspiciously serious engineering.

![Thirty-eight of the animals in both styles](docs/images/animals.png)

- **Woods and mountains:** deer, reindeer, moose, elk, roe, fallow, white-tailed, sika, axis and musk deer, muntjac, bison, ibex, boar, fox, wolf, lynx, bear, polar bear, rabbit
- **Hot places:** lion, lioness, tiger, zebra, giraffe, rhino, elephant, Asian elephant
- **Ice age:** mammoth
- **Farm:** horse, donkey, cow, bull, buffalo, sheep, ram, goat, pig, camel, llama, alpaca, dog, cat
- **Farm birds:** chicken, rooster, duck, goose, turkey, pigeon; `Youth` makes the chicks
- **Wild birds:** eagle, owl, crow, seagull
- **Reptiles:** crocodile, alligator, gharial, caiman, lizard, iguana, Komodo dragon, gecko, chameleon, bearded dragon, frilled lizard, skink, thorny devil
- **Turtles:** tortoise, giant tortoise, box, pond, musk, softshell, snapping, snake-necked and pig-nosed turtle, alligator snapper, matamata, sea turtle, Archelon
- **SNEKS™:** cobra, rattlesnake, viper, Gaboon, horned, bush and pit viper, coral snake, mamba, grass snake, python, boa, anaconda, sea snake
- **Frogs:** frog, bullfrog, toad, tree frog, poison dart frog, horned frog
- **Bats:** fruit bat, vampire bat, pipistrelle, long-eared bat, horseshoe bat, white bat
- **SPUDERS:** tarantula, wolf spider, jumping spider, black widow, garden spider, house spider
- **Fish:** clownfish, goldfish, angelfish, pufferfish, piranha, salmon, pike, catfish, koi, tuna, swordfish, sailfish, moray eel, anglerfish
- **Sharks and rays:** great white shark, hammerhead, tiger shark, whale shark, manta ray, stingray
- **Whales and dolphins:** dolphin, orca, beluga, narwhal, humpback whale, blue whale, sperm whale
- **Seals:** seal, sea lion, walrus, elephant seal
- **Sea reptiles:** Mosasaurus, Liopleurodon, Plesiosaurus, Elasmosaurus, Ichthyosaurus
- **Dinosaurs on two legs:** T. rex, Allosaurus, Carnotaurus, Spinosaurus, Dilophosaurus, Velociraptor, Utahraptor, Compsognathus, Gallimimus, Oviraptor, Therizinosaurus, Pachycephalosaurus
- **Dinosaurs on four:** Triceratops, Styracosaurus, Protoceratops, Stegosaurus, Kentrosaurus, Ankylosaurus, Parasaurolophus, Corythosaurus, Iguanodon, Brachiosaurus, Diplodocus, Apatosaurus

Each has:

- a body with one material and **no texture**; colours and soft shading live in the vertices
- tufts of longer hair for ruffs, crests and tails, and long locks for a horse's mane and tail, with one shared 256×256 texture
- a triangle budget you choose, fur included (150 to 12,000; the presets use 1,200 to 2,600, a mammoth 3,200, birds 900 to 1,400, fish 1,400, a whale shark 3,000, sea reptiles 2,000 to 2,400, dinosaurs 1,500 to 2,600)
- three levels of detail on one skeleton of 31 bones, plus up to 6 for swaying fur and 4 for every extra tail, 14 for a pair of wings and 6 for a trunk; birds need only 23, and a rooster 24; reptiles have 34, or 42 with a frill; turtles 34 or 36; snakes 27 or 28, and 34 with a hood; frogs 29, bats 49, spiders 43; fish and whales 17 to 20, a pufferfish 26, seals 22, sea reptiles 24 to 30; dinosaurs 32 to 38, and 8 more with a frill
- looping idle, walk, trot (not birds, rabbits, elephants, reptiles, snakes, frogs, bats, spiders, seals or dinosaurs), run, eat and look-around, a wing flap, take-off, flying, gliding and landing for birds and anything else with wings, a crow for roosters, a trumpet for elephants, swimming for reptiles, snakes and frogs at home in the water, a croak for frogs, a roost for bats, hanging on a thread for spiders that spin, hiding in the shell and lying on the back for turtles, a crawl up the beach for those with flippers, a roar for dinosaurs and sea reptiles with teeth, a bark for seals, swimming, dashing, leaping and flopping for fish, an attack that suits the animal, and a death; the last two play once
- planted feet, and fur and tails that swing after the body
- two styles: smooth *stylized* and faceted *low-poly*

The same recipe and seed always give the same animal. Another seed gives another individual; `Youth` turns it into a youngster.

| Running | Seeds 1–5 and a youngster | Levels of detail |
|---|---|---|
| ![Running](docs/images/run.png) | ![Individuals](docs/images/seeds.png) | ![Levels of detail](docs/images/lods.png) |

More pictures: [the horse](docs/images/horse.png), [the cow](docs/images/cow.png), [a herd](docs/images/herd.png), [the sheep](docs/images/sheep.png), [the ram](docs/images/ram.png), [ten more farm animals](docs/images/farm.png), [twelve wild ones](docs/images/wild.png), [the cats up close](docs/images/cats.png), [the farm birds](docs/images/birds.png), [the wild birds](docs/images/wild_birds.png), [birds in motion](docs/images/birds_moving.png), [flapping](docs/images/flap.png), [flying](docs/images/fly.png), [taking off](docs/images/takeoff.png), [landing](docs/images/land.png), [crowing](docs/images/crow.png), [walking](docs/images/walk.png), [trotting](docs/images/trot.png), [eating](docs/images/eat.png), [looking around](docs/images/look.png), [dying](docs/images/death.png)

## App

```
dotnet run -c Release --project src/BadWildlife.App
```

![The editor](docs/images/app.png)

Open a group, pick an animal, move sliders, click a variation to breed the next batch from it, and press **Export GLB**. The lock beside a slider keeps that setting out of the variations.

## Attacks

![Nine attacks at the moment they hit, in Godot](docs/images/attacks.png)

Every animal has an `Attack` clip that fits its body. **Attack** (Animal) picks another one it can do.

| Attack | Who | What happens |
|---|---|---|
| Bite | wolf, fox, dog, pig, camel, most lizards, horned frog, bats | Crouches, lunges, bites and shakes its catch |
| Swipe | cats, bears, rabbits | A cat strikes with one paw; a bear rears up and hits with both, and so does a rabbit |
| Butt | anything with horns or antlers, sheep, boar, rhino | Scrapes the ground, lowers its head and rams; a rhino or boar strikes upwards |
| Kick | horse, donkey, zebra, giraffe, llama, alpaca, musk deer | Weight on the forelegs, both hind feet out behind |
| Tusks | elephants, mammoth | Ears wide, trunk rolled in, tusks driven up |
| Peck | hens, ducks, geese, small birds | Two stabs with the wings half open |
| Talons | eagle, owl, rooster | Leaps up beating its wings, feet first |
| Snap | crocodiles, alligators | A bite with the whole jaw; `DeathRoll-loop` spins what it holds |
| Snap (turtles) | alligator snapper | The same bite, after a long wait with the mouth open |
| Strike (turtles) | snapping, softshell and snake-necked turtle, matamata | Folds its neck, and then the head is suddenly somewhere else |
| Ram (Butt, turtles) | tortoises | Head in, a run-up as long as its legs, and the edge of the shell into the rival |
| Lash | iguana | A blow with the tail |
| Tongue | chameleon, most frogs | Shoots its tongue farther than it is long |
| Threat | frilled lizard; spiders on request | The lizard opens mouth and frill, then rushes ahead; a spider rears up and shows its fangs |
| Rear and strike (Bite) | spiders | Front legs up, fangs out, then down on the prey |
| Pounce | jumping spider | Crouches, leaps several times its own length and hops back |
| Bite (in water) | piranha, sharks, orca, dolphin and most fish | Coils back, shoots ahead with its jaws open, and shakes its catch |
| Ram (Butt) | hammerhead, manta, whale shark, sperm whale | The same dash with the mouth shut and the head down |
| Slash | swordfish, sailfish, narwhal | Sword over to one side, then across through the shoal |
| Tail slap (Lash) | humpback and blue whale, stingray | A whale stands on its head and brings its flukes down; a ray throws its sting forward over its back |
| Puff (Threat) | pufferfish | Swallows water until it is a ball |
| Neck strike (Strike) | Plesiosaurus, Elasmosaurus | Folds its neck into an S and lets it fly, while the rest of it hardly moves |
| Bite and roll (Snap) | Mosasaurus, Kronosaurus | Grabs its catch and turns once around itself |
| Flipper slap (Swipe) | Archelon, sea turtle | Leans over, lifts one front flipper and brings it down |
| Tusks (seal) | walrus | Rears up on its flippers and stabs down |
| Bite (dinosaurs) | T. rex and other hunters | Two steps, jaws wide, a snap, and then the shaking starts |
| Pounce (dinosaurs) | raptors | A leap with both sickle claws first |
| Butt (dinosaurs) | Triceratops and its cousins, Pachycephalosaurus | A charge with the head down; the horned ones toss it upwards |
| Lash (dinosaurs) | Stegosaurus, Kentrosaurus, Ankylosaurus, Diplodocus | Winds the tail up to one side and brings it round to the other |
| Stomp | long necks, duckbills | Rears up on its hind legs and comes down on both forefeet |
| Swipe (dinosaurs) | Therizinosaurus | Arms wide, then one scythe after the other |
| Kick (dinosaurs) | Gallimimus, Oviraptor | Forwards, like an ostrich |
| Threat (dinosaurs) | the Spitter, a Dilophosaurus | Frill open, swaying, then a jerk ahead when it spits |
| Strike | snakes | Draws back, opens wide with its fangs out, and darts ahead faster than you can step back |
| Constrict | python, boa, anaconda | Bites, pulls its catch in, and squeezes in waves |

The clip starts and ends standing and stays in place, apart from the lunge itself. Its `contact` says how many seconds in the blow lands: deal the damage then. Only reptiles, frogs, snakes, fish, whales, seals, sea reptiles, dinosaurs and roosters have a jaw that opens, so a wolf still bites with its mouth shut.

## Reptiles

![Crocodile, alligator, gharial and caiman in Godot](docs/images/crocodiles.png)

![Nine lizards in Godot, the small ones enlarged](docs/images/lizards.png)

Reptiles are a third kind of body: low, with legs out to the sides, and a spine and tail that swing from side to side as they walk. Their lengths are shares of the trunk, so **Trunk length** sets the size.

- **Belly height**, **Leg length** and **Leg splay** go from a crocodile on its belly to a chameleon on stilts. **Sticky toes** makes a gecko's pads.
- **Head width**, **Snout width**, **Eyes on top**, **Eye turrets** and **Teeth** shape the face. The mouth opens and has an inside and a tongue.
- Plates, thorns, a fringe of spines, a throat flap, a casque and a folding frill dress it up.

Some come in kinds, under **Colours**, **Variety** or with `--variety`:

| Reptile | Varieties |
|---|---|
| Crocodile | Nile, Saltwater, Dwarf |
| Alligator | American, Banded, White |
| Iguana | Green, Red, Blue rock, Marine |
| Lizard | Green, Wall, Sand, Blue-tailed |
| Gecko | Tokay, Leopard, Day |
| Chameleon | Panther, Veiled, Jackson's |

`Swim-loop` belongs in the water with the back at the surface; like flying, it is up to the game to put the animal there. `Youth` makes hatchlings with big heads and eyes.

## Turtles

![Three giant tortoises behind a sea turtle, an alligator snapper with its lure out, and small turtles, one hiding and one on its back, to scale in Godot](docs/images/turtles.png)

Turtles on feet are reptiles whose trunk is a shell that never bends. The ones with flippers are built like the [sea reptiles](#sea-reptiles). The app shows all of them under *Turtles*.

- `Hide` plays once: down on the belly, head in, legs in. Then loop `Hidden-loop` for as long as the danger lasts; now and then it peeks out. `Emerge` plays once and ends standing. The three fit together without a jump.
- Snapping turtles have no `Hide`. Their shells are too small, and they prefer to bite. The horned Meiolania does not fit either.
- Snake-necked turtles and the matamata fold their necks sideways under the edge, so a bit of the face stays visible.
- `OnBack-loop` is a turtle lying on its back, waving its legs. Turning it over is up to your game.
- The alligator snapper idles with its mouth open and wiggles a pink worm on its tongue.
- Pond turtles, softshells and snappers have `Swim-loop`; tortoises and box turtles sink.
- The **Shell** sliders set its height, edge, steepness, plates, pyramids, ridge, saw teeth, rays, blotches and coloured edge. **Hides in its shell** at 0 removes the hiding clips. Turning **Shell length** up on a crocodile works as well, and nobody will stop you.

| Turtle | Varieties |
|---|---|
| Tortoise | Hermann, Greek, Russian, Leopard, Star, Radiated, Red-footed |
| Giant tortoise | Aldabra, Galápagos, Sulcata, Meiolania |
| Box turtle | Eastern, Ornate, Three-toed |
| Pond turtle | Red-eared slider, European, Painted, Map, Diamondback |
| Musk turtle | Stinkpot, Razorback, Mud |
| Softshell turtle | Spiny, Chinese, Giant |
| Snapping turtle | Mud, Black, Mossy |
| Alligator snapper | Bark, Mossy |
| Snake-necked turtle | Eastern, Red-bellied, Giant |
| Matamata | Leaf, Bark |

## SNEKS™

![Python, cobra, rattlesnake, mamba, vipers, sea snake and coral snake in Godot, not to scale](docs/images/snakes.png)

Like snakes, but more like venomous shoelaces. They have no legs and a chain of 22 bones from the head to the tip of the tail, so they really bend, coil and rear up.

- **Length** (Animal) is that of the whole snake in metres, from a bush viper of 0.6 to an anaconda of 6.
- **Coiled up** and **Rears up** decide how it rests: stretched out in bends, or in a pile with its head up. **Waviness** and **Waves** shape its way of going.
- **Hood** opens when a cobra looks about or strikes and folds away when it slithers. **Rattle** shakes by itself. **Frown**, **Oar tail**, fangs, horns and thorns do what they say.
- **Diamonds**, **Zigzag**, **Long stripes**, bands and spots draw the skin, and **Marking's edge** puts a border around them. All of it is in the vertices, without a texture.

In `Walk` and `Run` every part follows the part ahead of it, so a snake does not slide sideways. The horned viper sidewinds: it faces across its way and lifts its loops over the sand.

The mesh in the file lies straight, as rigs like it, so an engine shows a stick until a clip plays. The app and the pictures show the first frame of `Idle`.

![Snake varieties in Godot, not to scale](docs/images/snake_colours.png)

| Snake | Varieties |
|---|---|
| Cobra | Indian, King, Black, Red, Albino |
| Rattlesnake | Diamondback, Timber, Mojave |
| Viper | Adder, Red, Black |
| Bush viper | Green, Blue, Yellow, Red |
| Pit viper | Blue, Green, Eyelash |
| Coral snake | Coral, Milk snake, Blue |
| Mamba | Black, Green |
| Grass snake | Grass, Garter, Corn |
| Python | Burmese, Ball, Albino, Green tree |
| Boa | Red-tailed, Rainbow, Emerald |
| Sea snake | Banded, Yellow-bellied |

## Frogs

![Eight frogs and toads sitting and one leaping, in Godot, not to scale](docs/images/frogs.png)

A frog is a reptile's low body with a short back, a wide mouth and hind legs folded up like a Z. **Trunk length** sets the size, from a glass frog of 2 centimetres to a cane toad of 10.

- `Walk` and `Run` are hops: a push, a flight with the legs trailing behind, and a landing on the hands. `Swim-loop` kicks with both legs, and `Croak-loop` blows up the throat.
- The frogs and toads shoot out their tongues. The horned frog is mostly mouth, so it bites.
- **Sits up**, **Arm length**, **Warts**, **Vocal sac**, **Bars on the legs**, **Mask behind the eye** and **Colour of the flanks** have sliders of their own; webs and sticky toes come from the reptiles.
- `Youth` makes a froglet that still has some of its tadpole's tail.

| Frog | Varieties |
|---|---|
| Frog | Grass, Leopard, Pool, Moor |
| Bullfrog | Green, Brown, Albino |
| Toad | Common, Cane, Green, Fire-bellied |
| Tree frog | Red-eyed, European, White's, Glass |
| Poison dart frog | Blue, Strawberry, Golden, Green-and-black, Bumblebee |
| Horned frog | Green, Brown, Albino |

## Bats

![Bats flying, crawling and roosting in Godot, not to scale](docs/images/bats.png)

Bats have fur like other beasts, two small legs, and arms that are wings: upper arm, forearm, thumb and three long fingers with skin between them. **Wingspan** (Animal) sets the size.

- On the ground they fold their wings and walk on their wrists. `Run` is the vampire's gallop, where both wings push off together.
- `Fly-loop`, `Glide-loop`, `Flap-loop`, `TakeOff` and `Land` fit together as they do for birds. Small bats flutter and fruit bats row.
- `Roost-loop` hangs by the toes, wrapped in the wings. **The origin is where the toes hold on, and the bat is below it**, so put the animal at the branch or the ceiling.
- **Finger length**, **Skin between the legs**, **Nose leaf** and **Spike in the ear** shape them. **Wing length** below about 0.7 leaves a bat that cannot fly.

The mesh in the file lies with its wings spread level, as rigs like it. The app and the pictures show clips.

| Bat | Varieties |
|---|---|
| Fruit bat | Indian, Grey-headed, Black, Golden-crowned, Egyptian |
| Vampire bat | Common, White-winged, Black |
| Pipistrelle | Common, Noctule, Red, Hoary, Barbastelle |
| Long-eared bat | Brown, Grey, Spotted |
| Horseshoe bat | Greater, Lesser, Golden |
| White bat | Honduran, Ghost |

## Spiders

![A black widow hanging above seven other spiders in Godot, not to scale](docs/images/spiders.png)

A spider has nothing in common with the other skeletons: a stiff front body with eight eyes and two feelers, an abdomen on a thin stalk, jaws with fangs that fold out, and eight legs of four bones. **Leg span** (Animal) sets the size, from a centimetre to eight metres; a big one moves slower, so it looks heavy.

- Two sets of four legs take turns, so there are always feet on the ground on both sides. The abdomen never drags.
- **Pounce** (jumping spider) leaps and hops back; **Bite** rears up and strikes; **Threat** rears up, shows its fangs and stays there for a while. Every spider can do all three.
- `Dangle-loop` hangs head down on a thread. **The origin is the end of the abdomen, where the silk comes out, and the spider is below it.** The thread itself is not part of the model. Tarantulas and wolf spiders do not spin their way down.
- `Death` rolls it onto its back and curls its legs in.
- Hair grows on the body and on the legs; **Legs** and **Body** (Fur) set how much.
- **Shine** (Coat) polishes the skin, also in the exported material.
- **Leg length**, **Legs spread**, **Bent feet**, **Standing height** and the **Rear** sliders make anything from a crab-like lump to a grain of rice on threads.

| Spider | Varieties |
|---|---|
| Tarantula | Brown, Mexican red-knee, Goliath, Cobalt blue, Chilean rose, Zebra |
| Wolf spider | Common, Sand, Black |
| Jumping spider | Bold, Zebra, Red, Peacock |
| Black widow | Black, Redback, Brown, Thirteen-spot |
| Garden spider | Cross, Wasp, Green, Marbled |
| House spider | House, Giant, Cellar |

## Sea life

![Whales, sharks, a manta and smaller fish under water in Godot, not to scale](docs/images/sea.png)

Fish, sharks, rays and whales share one body that a wave runs through: sideways for fish, up and down for whales, and out through the wings of a ray. **Length** (Animal) sets the size from the nose to the end of the tail, swords and tusks not counted.

- **The origin is the middle of the body**, not the ground, so put the animal where it should swim.
- `Swim-loop` cruises and `Dash-loop` goes three times as fast. `Idle-loop` hovers, sculling with the side fins.
- `Leap` plays once: up through the surface, over, and back in. **Its origin is the surface of the water.** A big whale does not dive back in; it falls on its side. Salmon, tuna, swordfish, most sharks, mantas, dolphins and most whales can do it.
- `Flop-loop` is a small fish on dry land. **Its origin is on the ground.**
- `Death` rolls it belly up.
- **Wriggle** goes from a tuna, which only beats its tail, to an eel, which is all tail.
- **Fish** and **Fins** hold the rest: nose, forehead, mouth, hammer, sword, spiral tusk, barbels, lamp, gill slits, throat grooves, and every fin's size, place and shape. **Wings (ray)** makes a ray of anything.
- **Puffs up** (Fish) is how far a pufferfish blows up when it feels threatened.

![Seals, sea lions and a walrus on ice, with dolphins and a humpback leaping behind them](docs/images/seals.png)

Seals have the same spine with a neck, and flippers instead of fins. Their origin is on the ground.

- **Sits up** (Seal) decides how they get about. Above a third, they prop themselves up on their front flippers and walk on them, like a sea lion or walrus; below, they throw their bellies along the ground.
- A sea lion swims with its front flippers and a seal with its hind ones. `Bark-loop` says the rest.
- In `Idle-loop`, a seal lifts head and tail at once and looks like a banana. Real ones do this too.

| Animal | Varieties |
|---|---|
| Clownfish | Orange, Black, Maroon, Blue tang |
| Goldfish | Gold, Comet, Calico, Black moor, Red cap |
| Angelfish | Silver, Black, Gold, Emperor |
| Pufferfish | Spotted, Porcupine, Green, Smooth |
| Piranha | Red-bellied, Black, Silver |
| Salmon | Silver, Spawning, Rainbow trout, Brown trout |
| Pike | Northern, Muskellunge, Barracuda |
| Catfish | Wels, Channel, Albino, Red-tailed |
| Koi | Kohaku, Sanke, Showa, Ogon, Tancho, Asagi |
| Tuna | Bluefin, Yellowfin, Mackerel |
| Swordfish | Bronze, Blue, Violet |
| Sailfish | Blue, Bronze, Marlin |
| Moray eel | Green, Spotted, Zebra, Ribbon, River eel |
| Anglerfish | Brown, Black, Red |
| Great white shark | Great white, Blue shark, Mako, Blacktip reef |
| Hammerhead | Great, Scalloped, Bonnethead |
| Tiger shark | Tiger, Leopard, Bull |
| Whale shark | Blue-grey, Brown, Basking shark |
| Manta ray | Black, Reef, Night |
| Stingray | Sand, Blue-spotted, Black, white dots, Eagle ray |
| Dolphin | Bottlenose, Common, Pink river, Porpoise |
| Orca | Bull, Cow, Icy |
| Beluga | White, Young grey |
| Narwhal | Spotted, Old white, Cow |
| Humpback whale | Black, White-finned, Grey whale |
| Blue whale | Blue, Fin whale |
| Sperm whale | Grey, White |
| Seal | Harbour, Grey, Harp, Snow white pup, Leopard |
| Sea lion | Brown, Golden, Black, Fur seal, Bull with a mane |
| Walrus | Cinnamon, Pink, Grey-brown, Cow |
| Elephant seal | Bull, Cow, Grey bull |

## Sea reptiles

![A Mosasaurus with its jaws open among plesiosaurs, ichthyosaurs and turtles under water in Godot](docs/images/seareptiles.png)

None of them was a dinosaur. They are built like the fish above, with the same clips and the origin in the middle of the body, and have four flippers, each on three bones of its own.

- **Swims with flippers** (Sea reptile) decides who does the work. At 0 the tail does, as in a Mosasaurus or Ichthyosaurus; at 1 the trunk stays stiff and the flippers beat like wings, the hind pair half a beat later.
- `Roar` plays once, for everyone with teeth.
- Mosasaurus and Ichthyosaurus have a `Leap`. Twelve metres of lizard leaving the water is as sensible as it sounds.
- **Neck ends at** makes room for a neck between head and trunk; a long one gets up to six bones and the strike.
- **Shell** puts a carapace on it, and **Shell plates** goes from leather with ridges to plates. It is made for wide, flat bodies: on a tall, narrow fish such as a tuna most of it sinks into the back.
- `Crawl-loop` is a turtle hauling itself up the beach: both front flippers at once, then a breather. **Its origin is on the ground.** Turtles with feet are [further up](#turtles).
- **Teeth show** leaves them outside when the mouth closes, and **Hooked beak** is for turtles.

| Animal | Varieties |
|---|---|
| Mosasaurus | Storm, Reef, Rust, Tylosaurus |
| Liopleurodon | Magpie, Slate, Kronosaurus |
| Plesiosaurus | Olive, Blue, Nessie |
| Elasmosaurus | Blue-grey, Sand, Banded |
| Ichthyosaurus | Dusk, Silver, Shonisaurus |
| Archelon | Mud, Slate, Plated |
| Sea turtle | Green, Loggerhead, Hawksbill, Leatherback, Olive ridley, Kemp's ridley, Flatback |
| Pig-nosed turtle | River, Olive |

## Dinosaurs

![T. rex roaring among a Therizinosaurus, a Triceratops, long necks, raptors and three Compsognathus, all to scale in Godot](docs/images/dinosaurs.png)

**Size** is the height of the hips. A 3.4 m T. rex is therefore about 12 m long.

- On two legs they balance: the tail stays level behind the hips while the trunk tips forwards or back.
- The heavy ones never leave the ground. `Run-loop` is a fast walk for a T. rex or a Brachiosaurus, and a real run for a raptor.
- `Roar` plays once. Its `contact` says when the noise starts.
- `Eat-loop`: hunters bite, tear and swallow, plant eaters graze, and a Brachiosaurus or Therizinosaurus eats from the treetops.
- Long necks have up to six bones, so they bend evenly.
- The **Dinosaur** sliders hold the arms, hands, sickle claw, thumb spike, neck shield, crests, beak and feathers. Plates, sail, tail club, tail spikes, horns and armour are the ones other animals use as well, so a T. rex can have them too.
- `Youth` makes a hatchling with big eyes, and hardly any horns or armour.

![Styracosaurus, Carnotaurus, a fluffy T. rex, Kentrosaurus, Utahraptor and others](docs/images/dinosaurs2.png)

Hardly anything is known about their colours, so most of those are guesses. Some varieties are close relatives with other proportions.

| Dinosaur | Varieties |
|---|---|
| T. rex | Brown, Forest, Ash, Albino, Fluffy |
| Allosaurus | Tiger, Slate, Giganotosaurus |
| Carnotaurus | Red, Sand, Night |
| Spinosaurus | River, Swamp, Baryonyx |
| Dilophosaurus | Green, Blue crest, Spitter |
| Velociraptor | Tawny, Snowy, Raven, Deinonychus, Scaly |
| Utahraptor | Slate, Rust, Snowy |
| Compsognathus | Green, Sand, Ginger |
| Gallimimus | Tan, Grey, Pink neck |
| Oviraptor | Teal, Cassowary, Rose |
| Therizinosaurus | Brown, Panda, Moss |
| Pachycephalosaurus | Orange dome, Blue dome, Green |
| Triceratops | Grey-brown, Green, Slate, Torosaurus |
| Styracosaurus | Red-brown, Sand, Pachyrhinosaurus |
| Protoceratops | Sand, Red desert, Grey |
| Stegosaurus | Green, Rust, Slate |
| Kentrosaurus | Brown, Olive, Black tips |
| Ankylosaurus | Brown, Red, Stone |
| Parasaurolophus | Green, Sunset, Blue-grey |
| Corythosaurus | Ochre, Green, Edmontosaurus |
| Iguanodon | Olive, Brown, Grey |
| Brachiosaurus | Grey-green, Brown, Giraffe |
| Diplodocus | Striped, Green, Grey |
| Apatosaurus | Grey, Brown, Argentinosaurus |

## Elephants and mammoths

![Mammoth, African and Asian elephant in Godot](docs/images/elephants.png)

- **Trunk** (Head) hangs from the face on six bones of its own and keeps clear of the ground. It swings in a walk. In `Eat` it picks something up and rolls it to the mouth, and in `Trumpet` it goes up while the ears spread.
- **Elephant tusks**, **Tusks curl up** and **Tusk spread** (Weapons) go from an Asian elephant's short pair to a mammoth's spirals.
- **Elephant ears** replace the usual ears with flat ones; **Round** goes from the Asian shape to the big African one.
- An elephant never trots or gallops: its run is a fast walk with a foot always on the ground.

Trunk, tusks and ears work on every four-legged animal. Yes, on the cat too.

## Deer

![Nine kinds of deer in Godot](docs/images/deer.png)

**Antlers sweep ahead** bends the beams forwards like a white-tailed deer's, and **Shovels upright** raises a moose's shovels into a fallow buck's. **Spots on back only** keeps pale spots off neck, legs and belly.

## Paws

![Paws of a dog, a cat and a camel](docs/images/paws.png)

Paws have separate toes: four for dogs and cats, five for bears, two broad ones with a nail for a camel. **Toes** (Legs) changes the number. Farther away three toes stand for them, then one.

## Fur

**Furry all over** covers any animal, birds included, with one slider. **Hangs down** turns the coat from lying back to a mammoth's curtain.


Tufts are flat cards rooted in the skin. They take their colour and light from the skin below, so one grey texture serves every animal. The **Fur** sliders set where they grow, how long they are and which share of the triangles they get; a share of 0 leaves them out, and with them the texture and the second material. The low-poly style uses solid pointed tufts without a texture. The farthest level of detail has no fur.

**Long mane** and **Long tail hair** grow locks instead: bent strips that hang down. A mane falls to one side of the neck, and the seed picks the side. The skin under it takes the hair's colour, so the mane does not vanish at the farthest level. When a horse grazes, its mane stays on the neck; it does not hang down freely.

Tufts cover skin well where they are dense. A small share spread over a whole body looks moth-eaten: prefer one or two regions.

**Lion's mane** is a group of its own. The mane is part of the body: a mass over crown, cheeks, jaw, neck and breast with sculpted clumps, so its outline holds without any fur cards and at every level of detail. The locks on top grow the same way: back over the crown, out and down at the cheeks, straight down at the breast. **Fullness**, **Crown height**, **Cheek volume**, **Chest length**, **Darkness** and **Irregularity** shape it, and three colours blend from the face to the breast. It fits any four-legged animal. **Shoulder muscle** (under Legs) broadens shoulders and forelegs. **Above the feet** gives heavy horses their feathering.

![The lion and the lioness in Godot](docs/images/lion.png)

Standing, walking, and standing without fur cards: [four views of the lion](docs/images/lion_views.png)

**Bounce, with tail** sets how much hair and tail lag behind and swing back; 0 keeps them stiff and leaves the extra bones out. The swing is baked into the clips, so it works in any engine without a script or shader. It answers the clip, not the game: a sudden turn or a gust of wind does nothing.

## Wool

**Wool** thickens the body, neck and upper legs into a lumpy fleece. It is part of the body's shape, so it needs no texture, no second material and no extra triangles, and it is there at every level of detail. **Wool lumps** sets the size of the lumps; small ones need a bigger budget to show. **Wool on the head** adds an alpaca's topknot. With wool at 0 you get a shorn sheep.

## Horns, antlers and markings

One horn takes a few angles: how it leaves the head (**splay**, **lean back**) and how it bends on the way to its tip (**bend up** for a cow, **curl back** for a goat or a ram).

**Patches** covers a share of the coat with big irregular spots. The seed places them, differently on the left and the right, so every cow in a herd looks like itself.

**Stripes** run around the body, neck and legs; **Ragged stripes** turns a zebra into a tiger. **Net** draws a giraffe's pale lines, in the patch colour and at the patch size. **Spots** scatters dark dots over everything but the head.

They all stay sharp without a texture: their outlines are cut into the mesh, and the simplifier keeps them like it keeps the shape. That takes triangles, so a finely striped animal wants a bigger budget than a plain one. The farthest level of detail gets fewer, wider stripes and no spots.

**Antler shovels** flattens a stag's antlers into a moose's, **Horn knobs** turn points into a giraffe's stumps, and **Nose horn** grows a rhino's pair. **Mane colour** gives neck, breast and cheeks the hair colour. **Belt** draws a band around the middle: a Galloway's, or a shepherd dog's saddle.

## Birds

A bird is a different body: two legs, folded wings, a beak and a short stiff tail. The app shows only the sliders that do something for the animal you picked.

- **Comb**, **Wattles** and **Snood** dress a rooster or a turkey. **Bare face** is a red patch around the eye, or at 1 a bald head and neck.
- The **Muzzle** sliders shape the beak. **Flat bill** and **Webbed feet** make waterfowl.
- **Tail spread** opens the tail into a turkey's fan, **Tail folded up** gives a hen's tent, and **Sickle feathers** arch over a rooster's.
- **Head colour**, **Neck ring**, **Neck colour**, **Breast colour** and **Wing bar** paint a mallard or a pigeon.
- **Head bob** holds the head still over the ground while the body walks on; **Waddle** rolls it from foot to foot.

Every bird comes in several **varieties**. Choose one under **Colours** (or with `--variety`), or change a colour and the look becomes your own.

| Bird | Varieties |
|---|---|
| Chicken, rooster | Brown, White, Black, Speckled, Light Sussex, Buff, Blue |
| Duck | Mallard, Brown, White, Black, Blue |
| Goose | White, Grey, Saddleback |
| Turkey | Bronze, White, Red |
| Pigeon | Blue bar, Chequered, Red, White, Black, Pied |
| Eagle | Bald, Golden, White-tailed |
| Owl | Eagle owl, Snowy, Barn, Tawny |
| Crow | Black, Hooded, Rook |
| Seagull | Herring, Black-headed, Black-backed |

For farm birds and pigeons the seed picks one, so a flock is mixed by itself, and a hen and a rooster with the same seed are the same breed. Wild birds keep theirs until you change it, because there they are different species. Those share one size and build, apart from the ear tufts.

![Every variety except the hens, in Godot](docs/images/bird_colours.png)

![Seven hens and their chicks](docs/images/hens.png)

![A mixed flock in Godot](docs/images/flock.png)

**Speckles** are small two-triangle kites lying on body and wings, so they stay sharp without a texture. The farthest level of detail has none.

Birds wear no fur unless you raise **Furry all over**, so they have one material and no texture.

In `Flap` a bird rears up on its toes, beats its open wings five times and folds them again, all on the spot. The folded wing itself swings out. A sheet of flight feathers lies hidden inside it and slides out behind, so the open wing is broad; that takes 16 to 28 triangles a wing, less farther away. The outer half has a bone of its own: it bends when the wings beat, and slides outwards by `WingReach`, so that an eagle's wing opens to nearly twice its folded length. Long wings stop short of the ground while the bird stands, but in `Fly` they swing below its feet, so keep it well above the ground.

In the air a bone called `Keel` draws the belly up by a third of the body's depth, so birds fly slimmer than they stand.

`Hook` curves the beak, `Talons` gives strong toes with claws, and `FaceDisc`, `EarTufts` and `Frown` make faces for owls and eagles.

`Fly` is one beat of the wings, and `Glide` holds them out. Body level, feet tucked up, tail spread flat; ducks and geese stretch their necks. Like every clip they stay in place, at the height the bird stands: your game lifts it into the air and moves it at the clip's speed. `TakeOff` starts from standing and ends in the first frame of `Fly`; `Land` goes the other way, so `Idle`, `TakeOff`, `Fly`, `Land`, `Idle` join without a jump. Both play once. Their `contact` says how many seconds in the feet leave the ground or touch it: start climbing at that moment, and be down by then.

Birds with wings shorter than 0.6, such as chicks, do not fly. Whatever has both a comb and sickle feathers is a rooster: it also gets `Crow`, and a beak that opens. Chicks flap but do not crow.

![Wild birds in Godot](docs/images/wild_birds.png)

![Birds in flight in Godot](docs/images/sky.png)

![One flight, from take-off on the right to landing on the left](docs/images/flight.png)

![Wing flaps](docs/images/flap.png)

## Other parts

- **Curl** bends a tail upwards; past 360 it is a pig's corkscrew.
- **Splay** above about 110 lets the ears hang, like a dog's.
- **Camel hump** and **Camel humps** put one or two on the back, and **Dip** makes the neck sag.
- **Pupils** go from a goat's bar to a cat's slit. They only show in pale eyes.
- **Cat muzzle** turns a dog's muzzle into whisker pads, a small chin, a flat nose and a mouth line.
- **Tip brush** puts a lynx's tufts on the ears.
- **Beard**, **Standing mane**, **Shoulder cross** and **Eye rings** do what they say.

They work on every four-legged animal. A bearded cat is your own responsibility.

## Fantasy creatures

Every slider here starts at "nothing", so the real animals stay real until you touch one. All of it works on any four-legged animal; horn pairs, horn ridges and the head, feet and claw sizes also work on birds.

- **Horns** (Weapons): up to three **pairs**, set forward or back on the skull, with wound **ridges**. **Middle horn** makes a unicorn. **Fangs** grow into sabre teeth.
- **Back**: **Spikes, plates** in one or two rows. **Spike to plate** flattens them, **Up the neck** and **Down the tail** set how far they reach. **Sail** stretches a skin along the back.
- **Tail**: up to nine **Tails**, each with its own four bones, so nine tails add 32 bones. A **Club**, **Spikes at the end** and an **Arrowhead** go on every one of them.
- **Wings**: feathers, or a dragon's skin between long fingers (**Leathery**). **Length** is that of one open wing, in shoulder heights: 1.7 suits a pegasus, 2.1 a dragon. They add 14 bones, fold against the flank, and open for `Flap`. From a length of 0.9 the animal also gets `TakeOff`, `Fly`, `Glide` and `Land`, which work like the birds' clips. Young animals have short wings and stay on the ground.
- **Proportions**: **Front leg length** and **Hind leg length** (Legs) carry the body higher or lower without changing its size, and the animal grows by what the legs gain. **Whole head** scales the head with all that is on it; **Oversized paws** and **Oversized claws** do what they say.

Spikes, sail, club and arrowhead share one colour; wings have two of their own. All of them come out of the same triangle budget, and on a tight one they lose detail before the animal does; a many-tailed or furry creature looks better with 3,000.

![Eight creatures in Godot](docs/images/fantasy.png)

![Pegasus, dragon and manticore with their wings open and folded, in Godot](docs/images/wings.png)

Their recipes are in [examples](examples): open one in the app with **Open recipe**, or use `export --recipe examples/Kitsune.wildlife.json`.

## Breeds

Horses, dogs, cats and cows come in coats and breeds. A breed changes the build as well as the colours: size, legs, ears, muzzle, tail and hair. Choose one under **Colours**, **Variety**, or with `--variety`. Move any of its sliders and the animal becomes your own.

| Animal | Coats | Breeds |
|---|---|---|
| Horse | Bay, Chestnut, Black, Grey, Palomino, Pinto, Appaloosa | Arabian, Akhal-Teke, Friesian, Shire, Haflinger, Fjord, Shetland pony |
| Dog | | Farm dog, Labrador, Golden retriever, German shepherd, Husky, Border collie, Bernese, Dalmatian, Rottweiler, Greyhound, Dachshund, Corgi, Shiba, Poodle, Pug, Chihuahua |
| Cat | Ginger, Black, White, Blue, Tuxedo, Tabby, Calico | Siamese, Maine Coon, Persian |
| Cow | Holstein, Red Holstein | Jersey, Angus, Hereford, Highland, Charolais, Belted Galloway |

The seed picks one, so a herd is mixed by itself; seed 1 is the first in the list. Name a breed to get different animals of the same one.

![Dogs and cats at true size, in Godot](docs/images/pets.png)

![Horses and cows at true size, in Godot](docs/images/horses_cows.png)

## Command line

```
dotnet run -c Release --project src/BadWildlife.Cli -- export --species fox --seed 7 --out out
dotnet run -c Release --project src/BadWildlife.Cli -- export --species wolf --style lowpoly --budget 900 --variants 5 --out out
dotnet run -c Release --project src/BadWildlife.Cli -- export --species chicken --variety "light sussex" --out out
dotnet run -c Release --project src/BadWildlife.Cli -- export --species bear --fur 0 --out out
dotnet run -c Release --project src/BadWildlife.Cli -- export --recipe out/Fox.wildlife.json --out out
dotnet run -c Release --project src/BadWildlife.Cli -- sheet --view run --out run.png
```

An export writes one GLB per level of detail, a preview picture, and the `.wildlife.json` recipe that recreates the animal.

## Using the files

- Metres, +Y up, facing +Z, feet at the origin.
- Fur is a second material with an alpha cutoff, so it needs no sorting. It costs one extra draw call.
- Clips are `Idle-loop`, `Walk-loop`, `Trot-loop`, `Run-loop`, `Eat-loop`, `Look-loop`, `Attack` and `Death`; birds and winged animals add `Flap-loop`, `TakeOff`, `Fly-loop`, `Glide-loop` and `Land`, roosters `Crow-loop`, animals with a trunk `Trumpet-loop`, frogs `Croak-loop`, bats `Roost-loop`, spiders that spin `Dangle-loop`, seals `Bark-loop` and `Swim-loop`, dinosaurs and toothed sea reptiles `Roar`, and reptiles and frogs `Swim-loop` and `DeathRoll-loop` if they do that. Turtles have `OnBack-loop`, and `Hide`, `Hidden-loop` and `Emerge` if they fit into their shells; those with flippers have `Crawl-loop`. Rabbits, birds, elephants, reptiles, snakes, frogs, bats, spiders, seals and dinosaurs have no trot. Fish and whales have `Idle-loop`, `Swim-loop`, `Dash-loop`, `Eat-loop`, `Look-loop`, `Attack` and `Death`, and some have `Leap` and `Flop-loop`. Godot reads the ending and loops them; `Attack`, `Roar`, `Hide`, `Emerge`, `TakeOff`, `Land`, `Leap` and `Death` play once, and `Death` should hold its last frame.
- The origin is on the ground except in `Roost-loop`, where the bat hangs below it, and in `Dangle-loop`, where the spider does. Fish and whales have it in the middle of the body, except in `Leap` (surface of the water) and in `Flop-loop` and `Crawl-loop` (ground).
- `Death` falls to the animal's left and ends beside the origin. `Eat` starts with the head already down, so blend into it over about half a second.
- Clips play **in place**. Move the animal at the clip's `speed` (metres per second, in the animation's `extras`) and its feet will not slide.
- `--lods together` puts all three levels in one file. Viewers show them on top of each other: show one at a time, using the `maxDistance` in each mesh node's `extras`.

## How it works

`AnimalRecipe` → `Anatomy` (bones and legs) → `Flesh` (rounded cones melted into one distance field) → `Polygonizer` (dense surface) → `Simplifier` (down to the budget, minding colour and joints) → `Features`, `Ornaments` and `WingFeatures` (ears, eyes, antlers, hooves, spikes…) → `Fur` and `Hair` → `Export`. `Motion` makes the clips by placing the feet and solving the legs. `Death` fits the fall to the finished body, and `Sway` adds the swing of fur and tail.

`BirdFlesh`, `BirdFeatures` and `BirdMotion` are the bird's versions of those steps; everything else is shared. The `Reptile…` files do the same for reptiles, the `Turtle…` files put a shell on them, the `Snake…` files add the legless body and its movement, the `Frog…` files build on the reptiles and the `Bat…` files on the beasts, the `Spider…` files hold everything about spiders, the `Fish…` files everything that swims, with `SealMotion` for seals and the `SeaReptile…` files for flippers, necks and shells, the `Dino…` files build on the reptiles' heads and tails, and `AttackMotion` holds the attacks of beasts and birds.

A new four-legged animal or bird is a new preset in [Species.cs](src/BadWildlife.Core/Species.cs), a new reptile one in [ReptileSpecies.cs](src/BadWildlife.Core/ReptileSpecies.cs), a turtle in [TurtleSpecies.cs](src/BadWildlife.Core/TurtleSpecies.cs), a new snake one in [SnakeSpecies.cs](src/BadWildlife.Core/SnakeSpecies.cs), frogs and bats are in [FrogSpecies.cs](src/BadWildlife.Core/FrogSpecies.cs) and [BatSpecies.cs](src/BadWildlife.Core/BatSpecies.cs), spiders in [SpiderSpecies.cs](src/BadWildlife.Core/SpiderSpecies.cs), dinosaurs in [DinoSpecies.cs](src/BadWildlife.Core/DinoSpecies.cs), and sea life in [FishSpecies.cs](src/BadWildlife.Core/FishSpecies.cs), [SealSpecies.cs](src/BadWildlife.Core/SealSpecies.cs) and [SeaReptileSpecies.cs](src/BadWildlife.Core/SeaReptileSpecies.cs).

## Tests

```
dotnet test -c Release
```

They take up to an hour, and check budgets, closed surfaces, bone weights, rooted fur, repeatability, planted feet, snakes that do not slide, bats that hang by their toes, spiders with feet down on both sides, fish that beat their tails the right way, leaps that clear the water, trunks that stay under their shells, turtles that fit into theirs, dinosaurs that stand above their feet, smooth loops, falls that stay on the ground, attacks that come back to standing, swinging fur and the exported files.
