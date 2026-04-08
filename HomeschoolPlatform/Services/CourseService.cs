using HomeschoolPlatform.Models;

namespace HomeschoolPlatform.Services;

public class CourseService
{
    private readonly List<Course> _courses;

    public CourseService()
    {
        _courses = BuildCourses();
    }

    public List<Course> GetAllCourses() => _courses;
    public List<Course> GetCoursesForGrade(int grade) =>
        _courses.Where(c => c.MinGrade <= grade && c.MaxGrade >= grade).ToList();
    public Course? GetCourse(string id) => _courses.FirstOrDefault(c => c.Id == id);
    public List<Course> GetCoursesByCategory(string category) =>
        _courses.Where(c => c.Category == category).ToList();

    private static List<Course> BuildCourses() => new List<Course>
    {
        BuildGreekRomanMythology(),
        BuildNorseCelticMythology(),
        BuildScythianPoetry(),
        BuildVedicHymns(),
        BuildGeneticsVedicAge(),
        BuildLogicalThinkingAI(),
        BuildSacredGeometry(),
        BuildTestPrepReading()
    };

    private static Course BuildGreekRomanMythology() => new Course
    {
        Id = "greek-roman-mythology",
        Title = "Greek & Roman Mythology",
        Description = "Journey to Mount Olympus and discover the gods, heroes, and epic tales that shaped Western civilization. From Zeus and Athena to Hercules and Odysseus, explore the stories that ancient Greeks and Romans used to explain the world.",
        Category = "Humanities",
        Track = "Classical",
        AlternativeCourseId = "norse-celtic-mythology",
        MinGrade = 1, MaxGrade = 8,
        IconEmoji = "⚡", Theme = "olympus",
        MontessoriActivity = "Create your own myth! Choose a natural event (a thunderstorm, a rainbow, or an earthquake) and write or draw a story explaining how a Greek god caused it. Use at least three Olympian gods.",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "grm-1", Title = "The Olympian Gods", Type = LessonType.Reading,
                Content = "High atop Mount Olympus lived twelve powerful gods called the Olympians.\n\nZEUS was king of the gods, ruler of sky and thunder. His symbols were the eagle and the thunderbolt. HERA was Zeus's wife and queen, protecting marriage. Her animals were the peacock and cow.\n\nATHENA, goddess of wisdom, sprang fully grown from Zeus's forehead wearing armor! She gave Athens its name by gifting its people the olive tree.\n\nAPOLLO drove the sun chariot across the sky and was god of music, poetry, and healing. His twin ARTEMIS was moon goddess and huntress.\n\nPOSEIDON ruled the seas and caused earthquakes with his trident. DEMETER made crops grow — when her daughter Persephone was taken to the underworld, her grief brought winter.\n\nThe Romans had the same gods with different names: Zeus=Jupiter, Hera=Juno, Athena=Minerva, Poseidon=Neptune, Demeter=Ceres.",
                ActivityPrompt = "Draw your favorite Olympian god. Label their special symbols and write one sentence about their power.",
                Vocabulary = new List<string> { "Olympian", "deity", "mythology", "symbol", "divine" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Zeus / Jupiter", Definition = "King of the gods; ruler of sky and thunder; symbol is the thunderbolt" },
                    new FlashCard { Term = "Athena / Minerva", Definition = "Goddess of wisdom and warfare; Athens is named for her" },
                    new FlashCard { Term = "Poseidon / Neptune", Definition = "God of seas and earthquakes; carries a three-pronged trident" },
                    new FlashCard { Term = "Apollo", Definition = "God of the sun, music, poetry, and healing" },
                    new FlashCard { Term = "Demeter / Ceres", Definition = "Goddess of the harvest and seasons; her grief causes winter" }
                }
            },
            new Lesson
            {
                Id = "grm-2", Title = "The Myth of Persephone", Type = LessonType.Reading,
                Content = "Demeter had a beautiful daughter named Persephone who played in meadows. One day the earth cracked open and Hades, ruler of the underworld, swept Persephone away to his shadowy kingdom.\n\nDemeter searched in sorrow, letting crops die and earth grow cold. Zeus commanded Hades to return Persephone. But she had eaten six pomegranate seeds in the underworld — ancient law said anyone who ate food there must return. Hades had tricked her!\n\nZeus brokered a deal: six months above ground with Demeter, six months below with Hades. When Persephone returns, Demeter's joy brings spring. When she descends, Demeter's sadness brings autumn and winter.\n\nThis myth was the ancient Greek explanation for the four seasons — ancient science through story! The Eleusinian Mysteries were secret religious rituals based on this myth, practiced for nearly 2,000 years.",
                ActivityPrompt = "Make a Seasons Wheel! Draw a circle divided into four sections. In each section, draw what happens in that season and write which part of Persephone's story it represents.",
                Vocabulary = new List<string> { "underworld", "pomegranate", "seasons", "harvest", "ritual" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Persephone", Definition = "Daughter of Demeter; queen of the underworld for six months each year" },
                    new FlashCard { Term = "Hades", Definition = "God of the underworld; brother of Zeus and Poseidon" },
                    new FlashCard { Term = "Eleusinian Mysteries", Definition = "Ancient secret religious ceremonies based on the Persephone myth; practiced for 2,000 years" },
                    new FlashCard { Term = "Etiological myth", Definition = "A story that explains the origin of something in nature or culture" }
                }
            },
            new Lesson
            {
                Id = "grm-3", Title = "Odysseus and the Epic Journey", Type = LessonType.Reading,
                Content = "After the Trojan War, Odysseus (Ulysses in Latin) spent ten years trying to get home, filling Homer's epic poem The Odyssey (c. 800 BCE).\n\nOdysseus was the cleverest hero — it was his idea to build the Trojan Horse, a giant wooden horse filled with Greek soldiers that won the war after ten years of fighting.\n\nDuring his voyage home he faced: THE CYCLOPS POLYPHEMUS — a one-eyed giant whose cave trapped his men. Odysseus blinded him and escaped hidden under sheep, telling the giant his name was 'Nobody.'\n\nTHE SIRENS — sea creatures whose singing lured sailors to shipwreck. Odysseus plugged his crew's ears with wax and had himself tied to the mast.\n\nSCYLLA AND CHARYBDIS — a six-headed monster and a deadly whirlpool guarding a narrow strait.\n\nThe Odyssey teaches cleverness over brute force, loyalty, and the importance of home.",
                ActivityPrompt = "You are Odysseus! Write a journal entry describing one night on your voyage. What challenge did you face and how did your cleverness help you survive?",
                Vocabulary = new List<string> { "epic", "odyssey", "perseverance", "cunning", "Trojan Horse" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "The Odyssey", Definition = "Homer's epic poem about Odysseus's 10-year journey home after the Trojan War" },
                    new FlashCard { Term = "Cyclops", Definition = "A one-eyed giant; Odysseus blinded Polyphemus to escape his cave" },
                    new FlashCard { Term = "Sirens", Definition = "Sea creatures whose singing lured sailors to shipwreck; represent irresistible temptation" },
                    new FlashCard { Term = "Trojan Horse", Definition = "Odysseus's trick: a giant wooden horse hiding Greek soldiers, used to infiltrate Troy" }
                }
            },
            new Lesson
            {
                Id = "grm-4", Title = "Heroes and Monsters", Type = LessonType.Interactive,
                Content = "The greatest Greek hero was HERCULES (Herakles), son of Zeus, gifted with superhuman strength. He completed the Twelve Labors as punishment for a terrible act done in madness:\n• Slaying the Nemean Lion (skin could not be cut by any weapon)\n• Slaying the nine-headed Hydra (two heads grew back for each cut!)\n• Cleaning the Augean Stables (30 years of cattle dung — Hercules rerouted two rivers!)\n• Capturing the three-headed dog Cerberus from the underworld\n\nPERSEUS defeated Medusa, a Gorgon whose gaze turned people to stone. He used a mirrored shield from Athena (to see her reflection, not directly), winged sandals from Hermes, and an invisible helmet.\n\nTHESEUS defeated the Minotaur — half man, half bull — in the Labyrinth on Crete. Ariadne gave him a ball of thread to find his way out.\n\nLesson: Use your gifts wisely. Be clever as well as brave. Always complete what you start.",
                ActivityPrompt = "Design your own hero! Give them a name, a special power, a weakness (every hero has one!), and describe their great quest.",
                Vocabulary = new List<string> { "labor", "quest", "Minotaur", "Gorgon", "labyrinth" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Hercules / Herakles", Definition = "Strongest Greek hero; son of Zeus; completed the Twelve Labors" },
                    new FlashCard { Term = "Medusa", Definition = "A Gorgon whose gaze turned people to stone; slain by Perseus using a mirrored shield" },
                    new FlashCard { Term = "Minotaur", Definition = "Half-man, half-bull monster in the Labyrinth on Crete; defeated by Theseus" },
                    new FlashCard { Term = "Labyrinth", Definition = "A complex maze built to contain the Minotaur; designed by the inventor Daedalus" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "greek-roman-mythology",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "Who is the king of the Greek gods?", Choices = new List<string> { "Apollo", "Poseidon", "Zeus", "Hades" }, CorrectIndex = 2, Explanation = "Zeus is king of the Olympian gods. The Romans called him Jupiter." },
                new QuizQuestion { Question = "Why do we have winter, according to the myth of Persephone?", Choices = new List<string> { "Zeus is angry", "Demeter is sad because Persephone is in the underworld", "Poseidon made it cold", "Apollo's sun chariot breaks down" }, CorrectIndex = 1, Explanation = "When Persephone is in the underworld, her mother Demeter's grief causes winter." },
                new QuizQuestion { Question = "What clever trick did Odysseus use when the Cyclops asked his name?", Choices = new List<string> { "He said his name was Zeus", "He said 'Nobody'", "He refused to answer", "He gave a fake name" }, CorrectIndex = 1, Explanation = "Odysseus said 'Nobody' — so when he blinded the Cyclops, no one helped the giant." },
                new QuizQuestion { Question = "How did Perseus look at Medusa without being turned to stone?", Choices = new List<string> { "He wore a blindfold", "He looked at her reflection in a mirrored shield", "He closed his eyes", "He moved very fast" }, CorrectIndex = 1, Explanation = "Athena gave Perseus a mirrored shield so he could see Medusa's reflection safely." },
                new QuizQuestion { Question = "What is the Roman name for the Greek goddess Athena?", Choices = new List<string> { "Juno", "Diana", "Minerva", "Venus" }, CorrectIndex = 2, Explanation = "The Romans called Athena 'Minerva,' goddess of wisdom and warfare." }
            }
        }
    };

    private static Course BuildNorseCelticMythology() => new Course
    {
        Id = "norse-celtic-mythology",
        Title = "Norse & Celtic Mythology",
        Description = "Venture into the frost-bitten world of Asgard and the misty shores of ancient Ireland. Meet Odin the All-Father, Thor the Thunderer, the trickster Loki, and the Druids who kept ancient wisdom alive in the great forests of Europe.",
        Category = "Humanities",
        Track = "Alternative",
        AlternativeCourseId = "greek-roman-mythology",
        MinGrade = 1, MaxGrade = 8,
        IconEmoji = "🌿", Theme = "asgard",
        MontessoriActivity = "Runes were the Norse alphabet. Research the Elder Futhark rune alphabet (24 runes) and write your name in runes. Create a short sentence and translate it to share with a family member.",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "ncm-1", Title = "The Nine Worlds of Yggdrasil", Type = LessonType.Reading,
                Content = "At the center of Norse cosmology stands Yggdrasil, an enormous ash tree whose branches and roots connect nine worlds.\n\nASGARD — Home of the Aesir gods (Odin, Thor, Frigg), connected to humans by the rainbow bridge Bifrost.\nMIDGARD — The world of humans, encircled by the Midgard Serpent Jormungandr.\nJOTUNHEIM — Land of the frost giants, always at war with the gods.\nSVARTALFHEIM — Home of the dwarves, master craftsmen who forged Thor's hammer Mjolnir.\nNIFLHEIM — Realm of ice and mist.\nMUSPELHEIM — Realm of fire; its giant Surtr will set the world ablaze at Ragnarok.\nHELHEIM — Realm of the dead, ruled by Loki's daughter Hel.\n\nOdin sacrificed one eye to drink from Mimir's Well of Wisdom beneath Yggdrasil. He also hung himself on the tree for nine days to gain knowledge of the runes.",
                ActivityPrompt = "Draw the World Tree Yggdrasil! Show at least five of the nine worlds. Label each world and write one fact about it.",
                Vocabulary = new List<string> { "Yggdrasil", "cosmology", "Asgard", "Bifrost", "Ragnarok" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Yggdrasil", Definition = "The World Tree; a great ash tree connecting the nine Norse worlds" },
                    new FlashCard { Term = "Asgard", Definition = "Home of the Aesir gods: Odin, Thor, Frigg, and others" },
                    new FlashCard { Term = "Midgard", Definition = "The world of humans, surrounded by the Midgard Serpent Jormungandr" },
                    new FlashCard { Term = "Ragnarok", Definition = "The prophesied final battle that will destroy and then renew the world" }
                }
            },
            new Lesson
            {
                Id = "ncm-2", Title = "Odin, Thor, and Loki", Type = LessonType.Reading,
                Content = "ODIN THE ALL-FATHER is god of wisdom, war, poetry, and magic. He sacrificed one eye for wisdom at Mimir's Well. Two ravens — Huginn (Thought) and Muninn (Memory) — fly across the world and report back to him. He rides the eight-legged horse Sleipnir and carries the spear Gungnir. Thursday is 'Thor's Day,' Wednesday is 'Woden's Day' (Odin's Day).\n\nTHOR is the red-bearded god of thunder and protector of humanity. He wields Mjolnir, which always returns to his hand. Thor is tremendously strong and brave, spending his days fighting frost giants. Thursday is named for him.\n\nLOKI THE TRICKSTER is a shape-shifter who is neither fully good nor evil. He solves problems cleverly but also creates disasters. Once he transformed into a mare and fathered Sleipnir, Odin's eight-legged horse! Eventually Loki causes the death of Odin's son Baldr and is punished underground until Ragnarok.",
                ActivityPrompt = "Choose one of the three gods. Write a 'character profile' with their personality, powers, weaknesses, and most famous story.",
                Vocabulary = new List<string> { "All-Father", "raven", "Mjolnir", "trickster", "shape-shifter" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Odin", Definition = "All-Father of the Norse gods; one-eyed god of wisdom and war; rides Sleipnir" },
                    new FlashCard { Term = "Thor", Definition = "God of thunder who protects humanity; wields the returning hammer Mjolnir" },
                    new FlashCard { Term = "Loki", Definition = "Trickster god; shape-shifter who causes both solutions and catastrophes" },
                    new FlashCard { Term = "Huginn and Muninn", Definition = "Odin's two ravens, Thought and Memory, who fly the world to report back to him" }
                }
            },
            new Lesson
            {
                Id = "ncm-3", Title = "The Druids and Celtic Wisdom", Type = LessonType.Reading,
                Content = "While the Norse built longships in Scandinavia, Celtic peoples spread across Europe from Ireland to Turkey. Their spiritual leaders were called DRUIDS — scholar-priests who served as teachers, judges, and healers. They trained for twenty years and memorized all their knowledge orally rather than writing it down.\n\nThe TUATHA DE DANANN (TOO-ah-hah day DON-ahn) were the divine beings of Irish mythology. When humans arrived, they retreated into sidhe (SHEE) — fairy mounds underground.\n\nCELTIC SACRED ANIMALS: The STAG (wild nature, Cernunnos the horned god), the RAVEN (wisdom), the SALMON (all the world's wisdom in Irish myth), the HARE (moon magic).\n\nFOUR FESTIVALS: SAMHAIN (Oct 31) — when worlds were thinnest (became Halloween); IMBOLC (Feb 1) — spring's arrival; BELTANE (May 1) — fire and life; LUGHNASADH (Aug 1) — harvest festival.",
                ActivityPrompt = "Research the Celtic Ogham alphabet — ancient letters written as lines on stone or wood. Try writing your name in Ogham!",
                Vocabulary = new List<string> { "Druids", "Celtic", "Samhain", "oral tradition", "sacred" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Druids", Definition = "Celtic scholar-priests who trained 20 years and memorized all sacred knowledge orally" },
                    new FlashCard { Term = "Tuatha De Danann", Definition = "The divine beings of Irish mythology; retreated into fairy mounds when humans arrived" },
                    new FlashCard { Term = "Samhain", Definition = "Celtic festival on October 31st; ancient origin of Halloween; the veil between worlds was thin" },
                    new FlashCard { Term = "Cernunnos", Definition = "The Celtic horned god of the forest, animals, and the wild natural world" }
                }
            },
            new Lesson
            {
                Id = "ncm-4", Title = "Ragnarok: The End and Rebirth", Type = LessonType.Reading,
                Content = "Norse mythology has a prophesied END called Ragnarok — 'Twilight of the Gods.' Signs include Fimbulwinter: three winters with no summer between them.\n\nThen: the wolf Fenrir (Loki's son) breaks free. The Midgard Serpent rises from the ocean. The fire giant Surtr marches from Muspelheim.\n\nThe gods meet their fated enemies: Odin is swallowed by Fenrir. Thor kills Jormungandr but dies from its venom. Freyr dies because he gave away his magical sword. Heimdall and Loki kill each other.\n\nThe world sinks beneath the sea — then rises again, green and fresh. Two humans, Lif and Lifthrasir, survive hidden in the World Tree and repopulate the earth.\n\nWhat makes Norse mythology unique: even the gods must face death and change. Endings are also beginnings. The world is renewed through destruction — a powerful message about impermanence and resilience.",
                ActivityPrompt = "Compare Ragnarok to another story about the end or renewal of the world that you know. Write 3 similarities and 3 differences.",
                Vocabulary = new List<string> { "Ragnarok", "Fimbulwinter", "Fenrir", "rebirth", "fate" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Ragnarok", Definition = "The Norse end of the world and rebirth; the twilight of the gods" },
                    new FlashCard { Term = "Fenrir", Definition = "Monstrous wolf and son of Loki; destined to swallow Odin at Ragnarok" },
                    new FlashCard { Term = "Fimbulwinter", Definition = "Three consecutive winters with no summer; a sign that Ragnarok is coming" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "norse-celtic-mythology",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What is the name of the great tree connecting the nine Norse worlds?", Choices = new List<string> { "Bifrost", "Yggdrasil", "Mjolnir", "Asgard" }, CorrectIndex = 1, Explanation = "Yggdrasil is the World Tree, a giant ash tree whose branches and roots connect all nine Norse worlds." },
                new QuizQuestion { Question = "What did Odin sacrifice to gain wisdom at Mimir's Well?", Choices = new List<string> { "His hammer", "His ravens", "One of his eyes", "His horse" }, CorrectIndex = 2, Explanation = "Odin sacrificed one eye at the Well of Wisdom — which is why he is depicted with only one eye." },
                new QuizQuestion { Question = "Which Celtic festival became Halloween?", Choices = new List<string> { "Beltane", "Imbolc", "Lughnasadh", "Samhain" }, CorrectIndex = 3, Explanation = "Samhain (October 31st) was the Celtic festival when the veil between the living and spirit world was thinnest — it became Halloween." },
                new QuizQuestion { Question = "What does Ragnarok mean?", Choices = new List<string> { "Twilight of the Gods", "Birth of the World", "Thor's Battle", "Realm of Ice" }, CorrectIndex = 0, Explanation = "Ragnarok means 'Twilight of the Gods' — the prophesied end and rebirth of the Norse world." },
                new QuizQuestion { Question = "What were Druids?", Choices = new List<string> { "Norse warriors", "Celtic scholar-priests who memorized their knowledge orally", "Greek philosophers", "Roman soldiers" }, CorrectIndex = 1, Explanation = "Druids were Celtic priests and scholars who trained up to 20 years and memorized all sacred knowledge rather than writing it." }
            }
        }
    };

    private static Course BuildScythianPoetry() => new Course
    {
        Id = "scythian-poetry",
        Title = "Scythian Poetry & Steppe Cultures",
        Description = "Ride with the wind across the vast Eurasian steppes! The Scythians were fierce nomadic warrior-poets whose culture stretched from the Black Sea to Central Asia. Discover their golden artwork, warrior women (the real Amazons!), and how steppe cultures connected East and West.",
        Category = "Humanities",
        Track = "Classical",
        AlternativeCourseId = "vedic-hymns",
        MinGrade = 3, MaxGrade = 8,
        IconEmoji = "🏇", Theme = "steppe",
        MontessoriActivity = "The Scythians were master goldsmiths. Using clay or construction paper, create Scythian-style art featuring an animal (eagle, stag, panther, or horse) in a dynamic, curling pose — the 'animal style.'",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "sc-1", Title = "Who Were the Scythians?", Type = LessonType.Reading,
                Content = "From around 700-300 BCE, the Scythians were the most powerful people on the vast Eurasian steppe — a massive grassland stretching from Eastern Europe to Mongolia. They were horse-riding nomads, moving constantly rather than living in cities.\n\nScythians were so skilled on horseback that Greek and Persian writers were amazed — they could shoot arrows accurately at full gallop! They may have been among the first people to domesticate horses for riding.\n\nThe Greek historian Herodotus wrote about Scythian burial mounds called KURGANS, filled with golden treasure, weapons, and buried horses. \n\nAMAZONS: Herodotus described Scythian warrior women — the origin of the Greek Amazon myth! Archaeology confirmed this: about one-third of Scythian women in warrior graves had battle injuries. One young woman was buried with her horse, a battle-axe, and 40 golden arrowheads.\n\nScythian MUSIC included harps, flutes, and drums. Their songs celebrated brave deeds and the beauty of the steppe. Most poetry is lost — we only know it from fragments in Greek and Persian accounts.",
                ActivityPrompt = "Imagine you are a Scythian warrior poet. Write a short poem (4-8 lines) about riding across the steppe. Include at least two steppe animals (eagle, horse, wolf, deer).",
                Vocabulary = new List<string> { "nomad", "steppe", "kurgan", "Amazon", "archaeology" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Scythians", Definition = "Ancient nomadic horse-riding warrior culture of the Eurasian steppe, 700-300 BCE" },
                    new FlashCard { Term = "Kurgan", Definition = "Large burial mound used by Scythians; filled with treasure and buried horses" },
                    new FlashCard { Term = "Herodotus", Definition = "Ancient Greek historian called 'the Father of History'; wrote detailed accounts of Scythian culture" },
                    new FlashCard { Term = "Amazons", Definition = "Legendary warrior women; based on real Scythian women warriors confirmed by archaeology" }
                }
            },
            new Lesson
            {
                Id = "sc-2", Title = "The Silk Road and Cultural Exchange", Type = LessonType.Reading,
                Content = "The Scythians created the earliest version of the Silk Road — trade routes connecting China, Central Asia, Persia, and the Mediterranean. Steppe nomads carried goods and ideas across thousands of miles, spreading: Chinese silk to Greece, Persian art to Celtic design, and horse-riding across the ancient world.\n\nScythian ART is recognizable by its 'animal style' — horses, stags, eagles, and panthers in dynamic, curling poses — appearing in gold, bronze, and bone on jewelry and weapons.\n\nThe PAZYRYK culture of the Altai Mountains (related to Scythians) left remarkably preserved burial mounds frozen in permafrost. Archaeologists found: perfectly preserved tattoos showing mythological creatures, elaborate textiles, and the world's oldest known pile carpet (4th century BCE).\n\nThe Scythians show us that 'civilization' does not require cities or writing. Steppe peoples were sophisticated artists, traders, and warriors who connected the ancient world in unique ways.",
                ActivityPrompt = "Draw a 'trade map' of the Silk Road. Mark at least five ancient cities or regions and draw arrows showing what goods or ideas traveled between them.",
                Vocabulary = new List<string> { "Silk Road", "trade route", "permafrost", "mummy", "cultural exchange" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Silk Road", Definition = "Ancient network of trade routes connecting China, Central Asia, Persia, and the Mediterranean" },
                    new FlashCard { Term = "Animal style", Definition = "Distinctive Scythian art form: animals in curling, dynamic poses; seen in gold jewelry and weapons" },
                    new FlashCard { Term = "Pazyryk", Definition = "Scythian-related culture in the Altai Mountains; left remarkably preserved frozen mummies with tattoos" }
                }
            },
            new Lesson
            {
                Id = "sc-3", Title = "Scythian Religion and the Spirit World", Type = LessonType.Reading,
                Content = "Scythian religion was SHAMANISM — one of the world's oldest spiritual traditions. Shamans were healer-priests who entered trance states to travel to the spirit world for knowledge or healing, using music, drumming, and plant medicines.\n\nSCYTHIAN GODS: TABITI — goddess of the hearth fire; the most important deity (every family kept her fire burning). PAPAEUS — sky father god (similar to Zeus or Odin). API — earth mother goddess. OITOSYROS — sun god.\n\nHerodotus described a Scythian ritual: they built a small tent and threw hemp seeds on hot stones inside, shouting with joy — a purification and incense ceremony.\n\nScythian horses were sacred messengers between the worlds. Horse skulls placed on poles near burial mounds guarded the spirits within.\n\nThis worldview — where nature spirits, ancestors, and the living world are deeply connected — is shared by Indigenous cultures worldwide from Siberia to North America.",
                ActivityPrompt = "Research shamanism in one modern culture (Siberian, Mongolian, or Native American). Write five things they have in common with Scythian spiritual beliefs.",
                Vocabulary = new List<string> { "shamanism", "trance", "spirit world", "ancestor", "sacred" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Shamanism", Definition = "Ancient spiritual practice where a shaman travels to the spirit world for healing; one of the world's oldest religions" },
                    new FlashCard { Term = "Tabiti", Definition = "Scythian goddess of the hearth fire; the most important Scythian deity" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "scythian-poetry",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What kind of lifestyle did the Scythians have?", Choices = new List<string> { "They lived in large stone cities", "They were nomadic horse-riding people", "They were Mediterranean fishermen", "They built pyramids" }, CorrectIndex = 1, Explanation = "The Scythians were nomadic people of the Eurasian steppe, constantly moving with their horses and herds." },
                new QuizQuestion { Question = "What were 'kurgans'?", Choices = new List<string> { "Scythian war chariots", "Large burial mounds filled with treasure", "Sacred fire altars", "Nomadic tents" }, CorrectIndex = 1, Explanation = "Kurgans were large burial mounds in which Scythian kings were buried with golden treasures and horses." },
                new QuizQuestion { Question = "Which Greek myth was likely inspired by Scythian warrior women?", Choices = new List<string> { "The Minotaur", "Medusa", "The Amazons", "Pandora's Box" }, CorrectIndex = 2, Explanation = "The Greek myth of the Amazons was inspired by Scythian warrior women confirmed by archaeological burials." },
                new QuizQuestion { Question = "What is shamanism?", Choices = new List<string> { "A type of Scythian art", "A spiritual practice where healers travel between worlds", "A Scythian weapon", "Nomadic architecture" }, CorrectIndex = 1, Explanation = "Shamanism is one of the world's oldest spiritual traditions where a shaman travels to the spirit world for healing." },
                new QuizQuestion { Question = "What was the Silk Road?", Choices = new List<string> { "A road made of silk in China", "Ancient trade routes connecting China to the Mediterranean", "A Scythian horse trail", "The path of the sun" }, CorrectIndex = 1, Explanation = "The Silk Road was an ancient network of trade routes through which goods, ideas, and art spread between East Asia and the Mediterranean." }
            }
        }
    };

    private static Course BuildVedicHymns() => new Course
    {
        Id = "vedic-hymns",
        Title = "Vedic Hymns & Ancient India",
        Description = "Listen to the world's oldest poems! The Vedic hymns of ancient India were composed over 3,000 years ago. Explore Sanskrit, the language of the gods, discover ancient Indian mathematics and astronomy, and meet the vibrant Vedic pantheon.",
        Category = "Humanities",
        Track = "Alternative",
        AlternativeCourseId = "scythian-poetry",
        MinGrade = 3, MaxGrade = 8,
        IconEmoji = "🕉️", Theme = "vedic",
        MontessoriActivity = "Count in Sanskrit! 1-10: eka, dvi, tri, chatur, pancha, shat, sapta, ashta, nava, dasha. Notice the similarities to English (tri=three, nava=nine). Both come from Proto-Indo-European — the same ancient ancestor language!",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "vh-1", Title = "The Rigveda: World's Oldest Poems", Type = LessonType.Reading,
                Content = "The RIGVEDA (RIG-VAY-dah) is a collection of 1,028 hymns to the Vedic gods, composed in Sanskrit between 1700-1100 BCE. These were memorized and chanted by priests called BRAHMINS during fire ceremonies called YAGNAS — passed down word-for-word for over a thousand years before being written.\n\nThe NASADIYA SUKTA (Hymn of Creation) begins: 'There was neither non-existence nor existence then. There was neither the realm of space nor the sky beyond. What stirred? Where? In whose protection? Was there water, bottomlessly deep?' This 3,000-year-old hymn asks the same questions about the universe's origin that physicists ask today.\n\nSanskrit was so precisely constructed that scholars call it the world's most perfectly designed language. In 400 BCE, the grammarian Panini wrote Sanskrit rules with mathematical precision — the world's first formal grammar, not matched in Western linguistics until the 20th century.\n\nThe Aryans who composed the Rigveda migrated from the Eurasian steppe — related to the Scythians and ancestors of many Europeans!",
                ActivityPrompt = "Read an English translation of the Nasadiya Sukta (Rigveda 10.129). Then write your own 'Creation Hymn' of 4-6 lines asking profound questions about the universe.",
                Vocabulary = new List<string> { "Rigveda", "Sanskrit", "Brahmin", "hymn", "Indo-European" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Rigveda", Definition = "World's oldest religious text; 1,028 hymns composed in Sanskrit between 1700-1100 BCE" },
                    new FlashCard { Term = "Sanskrit", Definition = "Ancient language of India; one of the oldest known languages; ancestor of many modern languages" },
                    new FlashCard { Term = "Nasadiya Sukta", Definition = "The 'Hymn of Creation' in the Rigveda; asks profound questions about the origin of the universe" }
                }
            },
            new Lesson
            {
                Id = "vh-2", Title = "The Vedic Pantheon", Type = LessonType.Reading,
                Content = "Vedic gods were called DEVAS — notice how similar this is to Latin 'deus' (god) and English 'divine.' All come from the same Proto-Indo-European root *dyeu meaning 'sky/shine,' showing that Greek, Roman, Norse, and Vedic religions all grew from the same ancient source!\n\nINDRA — King of the devas, god of thunder and war, wielding the vajra (thunderbolt) and riding a white elephant. Compare him to Zeus and Thor — all three are thunder gods who are kings of their pantheons!\n\nAGNI — God of fire; the sacred flame of sacrifice. He existed in three forms: sun in the sky, lightning in the air, fire on earth. Every fire ceremony was a direct communication with Agni.\n\nUSHAS — Dawn goddess of extraordinary beauty: 'The young woman, brilliant with light, bestowing all riches, comes shining, rosy, foremost among all lights.'\n\nVARUNA — God of cosmic order (rita/rta), the law that keeps the universe functioning. He watches all moral actions with the stars as his eyes.\n\nRUDRA — Wild god of storms, healing, and poison; ancestor of the later god Shiva.",
                ActivityPrompt = "Create a Venn diagram comparing Indra and Zeus (thunder kings), Odin and Varuna (wisdom/order), Apollo and Agni (light/fire). What similarities tell you about ancient religions?",
                Vocabulary = new List<string> { "Deva", "Indra", "Agni", "Vajra", "Proto-Indo-European" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Deva", Definition = "Vedic word for deity; related to Latin 'deus' and English 'divine'; from Proto-Indo-European root meaning 'sky/shine'" },
                    new FlashCard { Term = "Indra", Definition = "King of the Vedic gods; thunder god who wields the thunderbolt vajra; most mentioned in the Rigveda" },
                    new FlashCard { Term = "Agni", Definition = "Vedic fire god; existed as sun, lightning, and earthly fire; carried offerings to the gods" }
                }
            },
            new Lesson
            {
                Id = "vh-3", Title = "Ancient Indian Mathematics and Astronomy", Type = LessonType.Reading,
                Content = "Ancient India was a powerhouse of mathematics and science. Many things we use every day came from ancient Indian discoveries.\n\nZERO: First fully developed in India by mathematician Brahmagupta (598-668 CE). Without zero, modern computing and the decimal system would be impossible!\n\nTHE DECIMAL SYSTEM: The 'Arabic numerals' (1,2,3...) actually originated in India — Arab mathematicians learned them from Indian scholars and spread them to Europe.\n\nSULBA SUTRAS (before 800 BCE): Contain the Pythagorean theorem (a²+b²=c²) — 300 years before Pythagoras was born! Used to construct fire altars of exact proportions.\n\nARYABHATA (476-550 CE): Correctly proposed that Earth rotates on its axis (not the sun moving around Earth), and calculated pi to 3.1416 — over 1,000 years before Europeans accepted Earth's rotation!\n\nGENETICS: The Charaka Samhita (ancient medical text) discusses how traits are passed from parents to children through 'seeds' — an early theory of genetics.",
                ActivityPrompt = "Calculate! Using a²+b²=c²: if one side of a right triangle is 3 and another is 4, what is the hypotenuse? The ancient Indian priests calculated this for their fire altars!",
                Vocabulary = new List<string> { "zero", "decimal", "astronomy", "theorem", "calculation" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Zero", Definition = "Concept of zero as a number developed in India; essential for all computing and the decimal system" },
                    new FlashCard { Term = "Sulba Sutras", Definition = "Ancient Indian texts before 800 BCE containing the Pythagorean theorem — centuries before Pythagoras" },
                    new FlashCard { Term = "Aryabhata", Definition = "Indian astronomer (476-550 CE) who correctly stated Earth rotates on its axis and calculated pi to 3.1416" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "vedic-hymns",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What is the Rigveda?", Choices = new List<string> { "An Indian astronomy textbook", "A collection of 1,028 Sanskrit hymns; one of the world's oldest texts", "A Norse mythology collection", "A Scythian war manual" }, CorrectIndex = 1, Explanation = "The Rigveda is a collection of 1,028 hymns in ancient Sanskrit, one of the oldest religious texts in history." },
                new QuizQuestion { Question = "Which mathematical concept was first fully developed in India?", Choices = new List<string> { "Multiplication", "Zero", "Addition", "Fractions" }, CorrectIndex = 1, Explanation = "Zero as a number was first fully developed in India. Without zero, modern computing would not exist." },
                new QuizQuestion { Question = "The Vedic thunder god Indra is most similar to which other gods?", Choices = new List<string> { "Hades and Hel", "Zeus and Thor", "Apollo and Odin", "Demeter and Agni" }, CorrectIndex = 1, Explanation = "Indra (Vedic), Zeus (Greek), and Thor (Norse) are all thunder gods who are kings of their pantheons — evidence of shared Proto-Indo-European religious roots." },
                new QuizQuestion { Question = "What astronomer correctly said Earth rotates on its axis over 1,000 years before Europeans accepted this?", Choices = new List<string> { "Brahmagupta", "Panini", "Aryabhata", "Varuna" }, CorrectIndex = 2, Explanation = "Aryabhata (476-550 CE) correctly proposed that Earth rotates on its axis and calculated the length of the year with remarkable accuracy." },
                new QuizQuestion { Question = "What does the shared root between Deva, deus, and divine reveal?", Choices = new List<string> { "They all mean fire", "They all come from the same Proto-Indo-European root meaning sky/shine", "They are borrowed from Greek", "They all come from Scythian" }, CorrectIndex = 1, Explanation = "Deva, deus, and divine all trace back to the Proto-Indo-European root *dyeu, showing that Vedic, Latin, and European languages share a common ancestor." }
            }
        }
    };

    private static Course BuildGeneticsVedicAge() => new Course
    {
        Id = "genetics-vedic",
        Title = "Genetics in the Vedic Age",
        Description = "What did ancient peoples understand about heredity? Discover the connections between ancient Vedic texts, Mendel's peas, and modern DNA science. Learn how genetics explains everything from eye color to why you look like your grandparents!",
        Category = "Science",
        Track = "Classical",
        MinGrade = 4, MaxGrade = 8,
        IconEmoji = "🧬", Theme = "genetics",
        MontessoriActivity = "Family Trait Survey! Make a chart with 5 traits (tongue rolling, attached earlobes, eye color, hair type, dominant hand). Survey 4 family members. Record results and see which traits are most common. Which parent does each person inherit their eye color from?",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "gen-1", Title = "Ancient Understandings of Heredity", Type = LessonType.Reading,
                Content = "Long before Gregor Mendel's pea plant experiments, ancient civilizations observed and theorized about heredity.\n\nINDIA: The Charaka Samhita (c. 400 BCE-400 CE) describes 'beeja' (seeds) as carriers of parental characteristics, noting children inherit features from both parents. It discusses hereditary diseases — remarkably close to the modern concept of genetic inheritance!\n\nBABYLON: Babylonians kept detailed horse and palm tree breeding records going back to 4,000 BCE — the oldest documented selective breeding in human history.\n\nGREECE: Aristotle argued traits came from both parents, carried in blood. He noted children sometimes resemble grandparents more than parents — genetics explains this through recessive genes!\n\nTHE VEDIC HORSE: The Ashvamedha ritual required the most perfect horse. Vedic priests tracked bloodlines carefully over generations — one of the world's oldest pedigree systems. They understood that breeding two fast horses made fast offspring.",
                ActivityPrompt = "Compare ancient and modern ideas! Make a two-column chart with 3 things ancient peoples believed about heredity vs. the modern scientific explanation for the same phenomenon.",
                Vocabulary = new List<string> { "heredity", "trait", "pedigree", "selective breeding", "recessive" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Heredity", Definition = "The passing of traits from parents to offspring through genes" },
                    new FlashCard { Term = "Charaka Samhita", Definition = "Ancient Indian medical text describing 'seeds' carrying parental traits — an early theory of genetic inheritance" },
                    new FlashCard { Term = "Selective breeding", Definition = "Choosing parents with desirable traits to produce offspring with those traits; practiced by ancient Babylonians" }
                }
            },
            new Lesson
            {
                Id = "gen-2", Title = "Mendel, DNA, and Modern Genetics", Type = LessonType.Reading,
                Content = "Gregor Mendel was an Austrian monk who, in the 1850s-60s, grew pea plants and discovered the mathematical rules of heredity.\n\nMENDEL'S KEY DISCOVERIES:\n1. DOMINANT AND RECESSIVE TRAITS: Purple-flowered peas crossed with white produced all purple offspring. But their offspring crossed with each other gave 3/4 purple and 1/4 white! The white trait was HIDDEN — recessive.\n2. THE 3:1 RATIO: Three dominant to one recessive, consistently.\n3. INDEPENDENT ASSORTMENT: Different traits are inherited independently.\n\nDNA: In 1953, Watson, Crick, and Franklin discovered the double helix structure. DNA (deoxyribonucleic acid) carries all genetic information, organized into GENES on 46 chromosomes (23 pairs — one from each parent).\n\nMODERN GENETICS AND ANCIENT INDIA: Ancient DNA studies have confirmed that the people who composed the Rigveda descended from both ancient Indus Valley farmers AND Eurasian steppe migrants. We can literally read ancient history in modern human DNA!",
                ActivityPrompt = "Punnett Square Practice! If both parents carry one dominant (B for brown eyes) and one recessive (b for blue eyes) gene, use a Punnett square to predict: what fraction of their children will have brown eyes? Blue eyes?",
                Vocabulary = new List<string> { "dominant", "recessive", "DNA", "gene", "chromosome" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Dominant trait", Definition = "A trait that shows up when at least one copy of the gene is present; represented by capital letter (B)" },
                    new FlashCard { Term = "Recessive trait", Definition = "A trait that only shows when two copies are present; hidden when a dominant copy is present (b)" },
                    new FlashCard { Term = "DNA", Definition = "The double-helix molecule that carries all genetic information in living things" },
                    new FlashCard { Term = "Punnett square", Definition = "A grid used to predict the probability of offspring inheriting particular gene combinations" }
                }
            },
            new Lesson
            {
                Id = "gen-3", Title = "Genetics and the Future", Type = LessonType.Reading,
                Content = "Genetics today is transforming medicine, agriculture, and our understanding of human history.\n\nCRISPR (Clustered Regularly Interspaced Short Palindromic Repeats): A revolutionary gene-editing tool discovered in 2012 by Jennifer Doudna and Emmanuelle Charpentier (2020 Nobel Prize). CRISPR works like molecular scissors that can cut DNA at precise locations — potentially curing genetic diseases like sickle cell anemia and cystic fibrosis. But it raises ethical questions: Should we edit human embryos? What about 'designer babies'?\n\nANCIENT DNA ARCHAEOLOGY: Scientists extract DNA from bones thousands of years old:\n• Neanderthals and modern humans interbred — most non-African humans carry 1-4% Neanderthal DNA!\n• The migrations of Vedic culture ancestors have been confirmed through DNA\n• Entirely unknown human species (Denisovans) were discovered from a single finger bone\n\nThe VEDIC CONNECTION: Recent ancient DNA studies (2019-2023) confirmed that Rigveda composers descended from both Indus Valley farmers AND Eurasian steppe migrants — DNA proved what linguists argued for 200 years!",
                ActivityPrompt = "Ethics Discussion: If CRISPR could edit out a gene causing a serious disease before birth, should scientists do it? Write a pros and cons list with at least 3 points on each side, then state your own opinion.",
                Vocabulary = new List<string> { "CRISPR", "gene editing", "ancient DNA", "ethics", "genomics" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "CRISPR", Definition = "Revolutionary gene-editing tool that can cut DNA precisely; discovered 2012; potential to cure genetic diseases" },
                    new FlashCard { Term = "Ancient DNA", Definition = "DNA from archaeological remains; allows scientists to trace human migrations across thousands of years" },
                    new FlashCard { Term = "Neanderthal", Definition = "Extinct human species; modern humans outside Africa carry 1-4% Neanderthal DNA, proving interbreeding occurred" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "genetics-vedic",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What did Gregor Mendel use for his genetics experiments?", Choices = new List<string> { "Dogs", "Pea plants", "Fruit flies", "Mice" }, CorrectIndex = 1, Explanation = "Mendel grew thousands of pea plants in his monastery garden, counting traits to discover the mathematical rules of heredity." },
                new QuizQuestion { Question = "What does 'recessive' mean in genetics?", Choices = new List<string> { "A very strong trait", "A trait that always shows up", "A trait that hides when a dominant gene is present", "A trait only in animals" }, CorrectIndex = 2, Explanation = "A recessive trait only shows when two copies of the recessive gene are present. One dominant gene hides it." },
                new QuizQuestion { Question = "What is CRISPR?", Choices = new List<string> { "An ancient Indian medical text", "A gene-editing tool that can cut DNA precisely", "A type of Punnett square", "DNA ancestry testing" }, CorrectIndex = 1, Explanation = "CRISPR is a revolutionary molecular tool that can edit genes with precision, potentially curing genetic diseases." },
                new QuizQuestion { Question = "What surprising fact have ancient DNA studies revealed about Neanderthals?", Choices = new List<string> { "They had blue eyes", "Most non-African humans carry 1-4% Neanderthal DNA", "They lived only in Asia", "They invented agriculture" }, CorrectIndex = 1, Explanation = "Ancient DNA research has shown that modern humans and Neanderthals interbred — most non-African people today carry 1-4% Neanderthal DNA." },
                new QuizQuestion { Question = "What molecule carries genetic information in living things?", Choices = new List<string> { "RNA", "Protein", "DNA", "Chromosome" }, CorrectIndex = 2, Explanation = "DNA (deoxyribonucleic acid) is the double-helix molecule that carries all genetic information in living organisms." }
            }
        }
    };

    private static Course BuildLogicalThinkingAI() => new Course
    {
        Id = "logical-thinking-ai",
        Title = "Introduction to Logical Thinking & AI",
        Description = "Ancient philosophers used logic to understand the world. Modern computers use logic to think! Discover how ancient Greek reasoning, Buddhist logic, and Vedic mathematics became the foundation of artificial intelligence and computing.",
        Category = "Computing",
        Track = "Classical",
        MinGrade = 2, MaxGrade = 8,
        IconEmoji = "🤖", Theme = "oracle",
        MontessoriActivity = "The Sieve of Eratosthenes: On graph paper, write numbers 1-100. Circle 2, cross out all multiples of 2. Circle 3, cross out all multiples of 3. Continue through 7. All remaining circled numbers are PRIME. You just ran an ancient algorithm — the same kind computers follow!",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "ai-1", Title = "Logic: From Aristotle to Computers", Type = LessonType.Reading,
                Content = "Over 2,300 years ago, Aristotle invented FORMAL LOGIC — rules for correct reasoning. His key tool was the SYLLOGISM:\n\nAll humans are mortal. (Premise 1)\nSocrates is a human. (Premise 2)\nTherefore: Socrates is mortal. (Conclusion)\n\nIf both premises are true and the logic is valid, the conclusion MUST be true. Aristotle was inventing programming logic 2,300 years early!\n\nIn 1847, George Boole created BOOLEAN LOGIC — using only TRUE and FALSE (1 and 0). He showed all logical reasoning could be reduced to these two values.\n\nBoolean logic became the foundation of modern computing. Every computer chip has billions of transistors that are either ON (1) or OFF (0). A modern CPU has over 50 billion transistors!\n\nBOOLEAN OPERATORS:\n• AND: Both must be true\n• OR: Either can be true\n• NOT: Reverses truth\n\nThese are used in search engines (cats AND dogs), database queries, and programming (if age >= 8 AND grade == 5).",
                ActivityPrompt = "Logic Puzzles!\n1. All gods are immortal. Zeus is a god. Is Zeus immortal?\n2. If it rains AND I have an umbrella, I stay dry. It's raining and I have an umbrella. Am I dry?\n3. Write your OWN syllogism with a true conclusion about mythology.",
                Vocabulary = new List<string> { "logic", "syllogism", "Boolean", "AND/OR/NOT", "premise" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Logic", Definition = "A system of rules for correct reasoning; invented by Aristotle; foundation of modern computing" },
                    new FlashCard { Term = "Syllogism", Definition = "Aristotle's logical argument structure: two premises lead to a guaranteed conclusion" },
                    new FlashCard { Term = "Boolean logic", Definition = "George Boole's system using only TRUE/FALSE (1/0); foundation of all digital computing" },
                    new FlashCard { Term = "Transistor", Definition = "Tiny electronic switch (ON=1, OFF=0) in computer chips; modern CPUs have 50+ billion" }
                }
            },
            new Lesson
            {
                Id = "ai-2", Title = "How AI Works: Teaching Machines to Think", Type = LessonType.Reading,
                Content = "Artificial Intelligence (AI) makes machines perform tasks requiring human-like intelligence. But how?\n\nTHE ORACLE ANALOGY: In ancient Greece, people traveled to Delphi to consult the Oracle. An AI is like a modern oracle: trained on enormous amounts of information, it can answer questions and spot patterns.\n\nMACHINE LEARNING: Instead of programming exact rules, we let computers LEARN from data — like a child learning. Teaching an AI to recognize a cat: show it 1 million labeled photos, and it adjusts internal 'weights' until it reliably identifies cats. This is called training a NEURAL NETWORK.\n\nNEURAL NETWORKS are modeled after the human brain. Thousands of artificial nodes connected in layers process information, with each connection having a 'weight' that adjusts during training.\n\nLARGE LANGUAGE MODELS (LLMs) like modern chatbots were trained on hundreds of billions of words. They learned patterns of language and can generate text, answer questions, and translate languages.\n\nIMPORTANT LIMITS: AI does not actually understand things the way humans do. It matches patterns. It can make up false information convincingly ('hallucination'). It requires enormous amounts of data.",
                ActivityPrompt = "Design your own training data! Write 5 examples that would teach an AI what a 'hero' is (from Greek mythology). What patterns would the AI learn? What mistakes might it make?",
                Vocabulary = new List<string> { "artificial intelligence", "machine learning", "neural network", "training data", "algorithm" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Artificial Intelligence", Definition = "Science of making computers perform tasks requiring human-like intelligence" },
                    new FlashCard { Term = "Machine Learning", Definition = "Teaching AI by showing it many examples; the computer finds patterns itself" },
                    new FlashCard { Term = "Neural network", Definition = "AI model inspired by the human brain; layers of connected nodes that process information" },
                    new FlashCard { Term = "Hallucination (AI)", Definition = "When AI confidently states false information because it is pattern-matching rather than truly understanding" }
                }
            },
            new Lesson
            {
                Id = "ai-3", Title = "Coding with Ancient Patterns", Type = LessonType.Reading,
                Content = "Programming gives precise instructions to computers. Many programming concepts mirror ancient ideas.\n\nVARIABLES are containers: name = 'Athena' or score = 42.\n\nLOOPS mirror repeating rituals: A Vedic ceremony might repeat a chant 108 times:\nFor i = 1 to 108:\n    Chant('Rigveda Verse')\n\nCONDITIONS are like choice-points in a myth:\nIf hero.Strength > monster.Strength:\n    hero.Wins()\nElse:\n    hero.MustBeClever()\n\nFUNCTIONS are named rituals you can call:\nPerformRitual('Yajna')\nSlayMonster('Hydra')\n\nALGORITHM TYPES:\nSEARCH — finding something in a list. Binary search cuts the problem in half each time, like opening a book to the middle rather than reading every page.\nSORT — arranging in order (ancient libraries arranged scrolls alphabetically).\nRECURSION — a function that calls itself, like a story within a story (common in the Mahabharata!).\n\nDEBUGGING: When code doesn't work, find and fix errors — requires the same skills as a mythological hero: patience, persistence, and lateral thinking.",
                ActivityPrompt = "Write an algorithm (plain English steps) for ONE of these: 1) Slaying Medusa step-by-step, 2) Finding prime numbers up to 30, 3) Getting ready for school. Be EXACT — computers take instructions literally!",
                Vocabulary = new List<string> { "algorithm", "variable", "loop", "condition", "function" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Variable", Definition = "A named container for storing a value in a program; like x = 5 or name = 'Thor'" },
                    new FlashCard { Term = "Loop", Definition = "Code that repeats instructions a specific number of times or until a condition is met" },
                    new FlashCard { Term = "Function", Definition = "A named block of reusable code that performs a specific task; like a named ritual" },
                    new FlashCard { Term = "Algorithm", Definition = "A precise set of step-by-step instructions; ancient Sieve of Eratosthenes is a classic algorithm" }
                }
            },
            new Lesson
            {
                Id = "ai-4", Title = "Data & The Digital Oracle", Type = LessonType.Reading,
                Content = "Ancient oracles and modern AI share a connection: both are asked to predict the future based on patterns from the past. The Babylonians collected astronomical data for centuries and used it to predict eclipses — exactly what modern data science does.\n\nDATA STRUCTURES organize information:\n• LISTS: [Monday, Tuesday, Wednesday...]\n• DICTIONARIES: {zeus: 'thunder', poseidon: 'sea', hades: 'underworld'}\n• TREES: Hierarchical like Yggdrasil's branches\n• GRAPHS: Connected nodes like relationships between Olympic gods\n\nAI ETHICS — THE ORACLE'S RESPONSIBILITY: Ancient oracles had tremendous power; their prophecies could lead to wars or peace. Modern AI has similar power:\n\nBIAS: AI trained on biased data produces biased results. An AI trained mostly on male doctors might assume 'doctor' means male.\nPRIVACY: AI collects and uses personal data. Who owns it?\nDEEPFAKES: AI can create convincing fake videos of real people.\n\nLearning to use AI wisely, question its outputs, and understand its limits is one of the most important skills for your generation.",
                ActivityPrompt = "Data analysis! Pick any mythology. Create a 'database' entry for 5 gods: Name, Domain, Symbol, Culture. Then write one question your database could answer.",
                Vocabulary = new List<string> { "data", "data structure", "ethics", "bias", "algorithm" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Data", Definition = "Recorded information; the raw material that AI systems learn from" },
                    new FlashCard { Term = "Dictionary (data structure)", Definition = "A collection of key-value pairs; like a glossary with word:definition pairs" },
                    new FlashCard { Term = "AI bias", Definition = "When AI produces unfair results because it was trained on biased or incomplete data" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "logical-thinking-ai",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "Who invented formal logic with the syllogism?", Choices = new List<string> { "Plato", "Aristotle", "Zeus", "Pythagoras" }, CorrectIndex = 1, Explanation = "Aristotle (384-322 BCE) invented formal logic and the syllogism, laying the groundwork for modern computer science." },
                new QuizQuestion { Question = "What is Boolean logic?", Choices = new List<string> { "Logic based on stories", "Logic using only TRUE and FALSE (1 and 0)", "A type of Greek philosophy", "Logic about numbers only" }, CorrectIndex = 1, Explanation = "George Boole created Boolean logic using only TRUE/FALSE (1/0), which became the foundation of all digital computers." },
                new QuizQuestion { Question = "In programming, what is a LOOP?", Choices = new List<string> { "A type of data", "An error in the code", "Instructions that repeat multiple times", "A function that stores values" }, CorrectIndex = 2, Explanation = "A loop repeats a set of instructions, like chanting a hymn 108 times or counting through numbers." },
                new QuizQuestion { Question = "How does machine learning work?", Choices = new List<string> { "The programmer writes every possible rule", "The AI learns patterns from large amounts of examples", "The computer connects to the internet", "Scientists copy the human brain exactly" }, CorrectIndex = 1, Explanation = "Machine learning teaches AI by showing it millions of examples and letting it find patterns, rather than programming every rule." },
                new QuizQuestion { Question = "What is 'AI bias'?", Choices = new List<string> { "When AI prefers one programming language", "When AI produces unfair results because of biased training data", "When AI works too slowly", "When AI gives wrong math answers" }, CorrectIndex = 1, Explanation = "AI bias occurs when a model trained on unrepresentative data makes unfair or inaccurate predictions." }
            }
        }
    };

    private static Course BuildSacredGeometry() => new Course
    {
        Id = "sacred-geometry",
        Title = "Sacred Geometry & Mathematics",
        Description = "Ancient architects, priests, and mathematicians discovered that certain shapes and numbers appear everywhere in nature. From shell spirals to temple proportions, sacred geometry connects art, architecture, and mathematics across civilizations.",
        Category = "Science",
        Track = "Classical",
        MinGrade = 2, MaxGrade = 8,
        IconEmoji = "��", Theme = "geometry",
        MontessoriActivity = "Golden Spiral Hunt! Find a pinecone, sunflower, or nautilus shell image. Count the spirals going clockwise and counterclockwise. You'll find Fibonacci numbers: 8 and 13, or 13 and 21! These spirals follow the Golden Ratio — the ancient 'divine proportion.'",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "sg-1", Title = "The Language of the Cosmos", Type = LessonType.Reading,
                Content = "Pythagoras declared: 'All is number.' He believed mathematical relationships revealed a hidden divine order of the universe.\n\nTHE FIBONACCI SEQUENCE: First discovered by Vedic mathematician Virahanka around 600 CE. Start with 0 and 1, then add the two previous numbers:\n0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55...\n\nThis sequence appears throughout nature:\n• Sunflower seeds spiral in Fibonacci numbers (34 and 55 spirals)\n• The branching of trees, veins, and rivers\n• The bones in your fingers follow Fibonacci ratios!\n\nTHE GOLDEN RATIO (φ = 1.618...): Dividing consecutive Fibonacci numbers approaches the Golden Ratio. Greek architects used it in the Parthenon. It appears in the nautilus shell.\n\nPLATO'S SOLIDS: Five perfect 3D shapes — tetrahedron (4 triangles), cube (6 squares), octahedron (8 triangles), dodecahedron (12 pentagons), icosahedron (20 triangles) — were considered the building blocks of the universe. Modern chemistry reveals many molecules naturally form these shapes!",
                ActivityPrompt = "Generate the first 15 Fibonacci numbers. Then divide each by the one before it. What number are you approaching? How close to 1.618 do you get by the 15th division?",
                Vocabulary = new List<string> { "Fibonacci", "Golden Ratio", "proportion", "Platonic solid", "sequence" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Fibonacci sequence", Definition = "0,1,1,2,3,5,8,13... each number is the sum of the two before it; appears throughout nature" },
                    new FlashCard { Term = "Golden Ratio (φ)", Definition = "Approximately 1.618; approached by consecutive Fibonacci numbers; used in ancient architecture and art" },
                    new FlashCard { Term = "Platonic solids", Definition = "Five perfect 3D shapes associated with elements; tetrahedron, cube, octahedron, dodecahedron, icosahedron" }
                }
            },
            new Lesson
            {
                Id = "sg-2", Title = "Sacred Architecture and Hidden Math", Type = LessonType.Reading,
                Content = "The great monuments of the ancient world encode sophisticated mathematical relationships.\n\nGREAT PYRAMID OF GIZA (2560 BCE): The ratio of perimeter to height equals 2π. The King's Chamber uses perfect 3-4-5 right triangles. The sides align to true north with an error of only 0.05 degrees.\n\nTHE PARTHENON (Athens, 447-432 BCE): Greek architects used the Golden Ratio throughout. The facade rectangle is a 'golden rectangle.' These proportions feel naturally beautiful — because the same ratios appear in our own faces!\n\nSTONEHENGE (3000-2000 BCE): Aligned to sunrise at the summer solstice and sunset at the winter solstice. Essentially an astronomical calculator built using geometry alone.\n\nANCIENT INDIAN TEMPLES: Vedic fire altars (Sulba Sutras, 800 BCE) required bird-shaped altars built from square bricks that must double in area each year while keeping the same shape — requiring square roots! This work independently proved the Pythagorean theorem.\n\nNAVAJO sand paintings, Celtic knotwork, Islamic geometric art, and Hindu yantras all use sacred geometry as both art and meditation on cosmic order.",
                ActivityPrompt = "Design a 'sacred space'! On graph paper, design a small building using at least ONE geometric concept from this lesson (golden ratio, Fibonacci proportions, or compass alignment). Explain your design choices.",
                Vocabulary = new List<string> { "phi", "Parthenon", "solstice", "proportion", "alignment" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Solstice", Definition = "When the sun reaches its highest or lowest point in the sky; important in ancient cultures worldwide" },
                    new FlashCard { Term = "Golden rectangle", Definition = "A rectangle whose length:width ratio equals the Golden Ratio (1.618); considered most aesthetically pleasing" }
                }
            },
            new Lesson
            {
                Id = "sg-3", Title = "Fractals, Chaos, and the Mathematics of Nature", Type = LessonType.Reading,
                Content = "In 1975, Benoit Mandelbrot discovered FRACTALS — mathematical patterns that repeat at every scale. They are infinitely complex yet generated by simple rules.\n\nFractals describe the natural patterns Euclid's 'perfect' geometry cannot:\n• Coastlines and river systems\n• The branching of trees, lungs, and blood vessels\n• Snowflake crystals and mountain ranges\n\nANCIENT AWARENESS of self-similar patterns:\n• Hindu and Buddhist MANDALAS represent the self-similar structure of the cosmos — the same pattern at every level from individual to universe\n• The CELTIC TRISKELION (triple spiral) appears at Newgrange, Ireland (3200 BCE — older than Stonehenge!), echoing galaxy and weather spirals\n• YGGDRASIL: The World Tree branches into nine worlds, each with its own internal structure — a fractal universe!\n\nCHAOS THEORY: Small changes can create huge different outcomes — the 'butterfly effect.' Ancient oracles understood this: predictions could not be certain because small events could change everything.\n\nFRACTALS IN COMPUTING: Computer-generated mountains, clouds, and forests all use fractal mathematics. The same equations that describe tree branching are used in games to create realistic landscapes!",
                ActivityPrompt = "Fractal art! Draw a 'Koch snowflake': Start with an equilateral triangle. On each side, add a smaller equilateral triangle in the middle third. Repeat on the new sides. After 3 iterations, you have an infinitely complex snowflake from a simple rule!",
                Vocabulary = new List<string> { "fractal", "self-similar", "chaos theory", "mandala", "infinite" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Fractal", Definition = "A mathematical pattern that repeats at every scale of magnification; describes natural shapes like coastlines" },
                    new FlashCard { Term = "Mandala", Definition = "Circular geometric design in Hindu/Buddhist art representing the self-similar structure of the cosmos" },
                    new FlashCard { Term = "Chaos theory", Definition = "The mathematics of systems where small changes lead to unpredictable outcomes; the 'butterfly effect'" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "sacred-geometry",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What is the next number in the Fibonacci sequence: 0, 1, 1, 2, 3, 5, 8, __?", Choices = new List<string> { "11", "13", "16", "10" }, CorrectIndex = 1, Explanation = "In the Fibonacci sequence, each number is the sum of the two before it. 5 + 8 = 13." },
                new QuizQuestion { Question = "What is the Golden Ratio approximately equal to?", Choices = new List<string> { "3.14", "1.618", "2.718", "1.414" }, CorrectIndex = 1, Explanation = "The Golden Ratio (φ) is approximately 1.618. It appears in ancient architecture, art, and throughout nature." },
                new QuizQuestion { Question = "What mathematical pattern do fractals show?", Choices = new List<string> { "Straight lines", "Perfect circles", "Self-similar patterns at every scale of magnification", "Random disorder" }, CorrectIndex = 2, Explanation = "Fractals are patterns that repeat at every scale — they look the same whether you zoom in or out." },
                new QuizQuestion { Question = "What is Stonehenge aligned to?", Choices = new List<string> { "The North Star", "Sunrise at summer solstice and sunset at winter solstice", "Due east", "The constellation Orion" }, CorrectIndex = 1, Explanation = "Stonehenge's main axis aligns to summer solstice sunrise and winter solstice sunset, making it an ancient astronomical calculator." },
                new QuizQuestion { Question = "The Sulba Sutras (ancient India, 800 BCE) are famous for containing what theorem?", Choices = new List<string> { "The Fibonacci sequence", "The Pythagorean theorem — centuries before Pythagoras", "The Golden Ratio", "Fractal geometry" }, CorrectIndex = 1, Explanation = "The Sulba Sutras contain the Pythagorean theorem around 800 BCE — 300 years before Pythagoras was born." }
            }
        }
    };

    private static Course BuildTestPrepReading() => new Course
    {
        Id = "test-prep-reading",
        Title = "Standardized Test Prep: Reading",
        Description = "Sharpen your reading comprehension skills using passages from classical myths, ancient history, and world literature. Learn the test-taking strategies that work for any standardized reading section.",
        Category = "Test Prep",
        Track = "Classical",
        MinGrade = 2, MaxGrade = 8,
        IconEmoji = "📖", Theme = "library",
        MontessoriActivity = "Build a Vocabulary Journal! Each day this week, find one new word — in a book, on a sign, or from this course. Write the word, its definition, its origin language (Latin, Greek, Sanskrit?), and use it in a sentence. By year's end you'll have 300+ new words!",
        Lessons = new List<Lesson>
        {
            new Lesson
            {
                Id = "tpr-1", Title = "Main Idea and Supporting Details", Type = LessonType.Reading,
                Content = "One of the most important reading skills is finding the MAIN IDEA — what the passage is mostly about — and identifying the SUPPORTING DETAILS that prove it.\n\nREAD THIS PASSAGE:\n'The ancient Library of Alexandria, built around 300 BCE, was one of the greatest intellectual achievements in human history. At its height, it contained over 700,000 scrolls — virtually all known written knowledge. Scholars traveled from as far as India and Rome to study there. Its directors commissioned translations from Egypt, Babylon, Greece, Persia, and the Hebrew tradition. When a ship arrived in Alexandria's harbor, officials borrowed and copied any books aboard before returning them. The library supported mathematicians like Euclid (who developed geometry there) and Eratosthenes (who calculated Earth's circumference). Tragically, it was gradually destroyed over centuries.'\n\nMAIN IDEA: The Library of Alexandria was one of history's greatest centers of human knowledge.\n\nSUPPORTING DETAILS: 700,000+ scrolls; scholars from India and Rome; copied books from ships; supported Euclid and Eratosthenes.\n\nTEST STRATEGIES:\n1. Read the WHOLE passage before answering\n2. Look for the TOPIC SENTENCE (usually first or last sentence)\n3. Ask: 'What is this mostly trying to tell me?'\n4. Wrong answers often include TRUE facts that are not the MAIN point",
                ActivityPrompt = "Find a paragraph in any book. Write: 1) The main idea in your own words, 2) Three supporting details, 3) One question about the paragraph a test might ask.",
                Vocabulary = new List<string> { "main idea", "supporting detail", "topic sentence", "inference", "passage" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Main idea", Definition = "What a passage is mostly about; the central point the author is making" },
                    new FlashCard { Term = "Supporting detail", Definition = "A fact, example, or reason that explains or proves the main idea" },
                    new FlashCard { Term = "Distractor", Definition = "On tests: an answer choice that seems correct but doesn't answer the actual question" }
                }
            },
            new Lesson
            {
                Id = "tpr-2", Title = "Making Inferences", Type = LessonType.Reading,
                Content = "An INFERENCE is a logical conclusion drawn from evidence in the text, even when not stated directly. Making inferences is like being a detective — you use clues to figure out what the author implies.\n\nREAD THIS PASSAGE:\n'When Odysseus arrived at Ithaca after twenty years away, he disguised himself as an old beggar. His faithful dog Argos, old and lying neglected in a pile of dung, pricked up his ears and wagged his tail when he saw his master — then died. At the feast hall, Odysseus found 108 suitors eating his food and competing to marry his wife Penelope.'\n\nINFERENCE QUESTIONS:\nQ: Why did Odysseus disguise himself?\nText doesn't say directly — we INFER: he didn't want the suitors to know he was back because he was outnumbered 108 to 1 and needed a plan.\n\nQ: What does Argos's reaction tell us?\nArgos recognized his master after 20 years then died — we infer the dog waited faithfully all those years.\n\nINFERENCE FORMULA: Clue from text + What I already know = Inference\n\nCOMMON TYPES ON TESTS:\n• Author's purpose: WHY did the author write this?\n• Tone: What feeling does the word choice create?\n• Character motivation: WHY did a character act?\n• Cause and effect: What will happen next?",
                ActivityPrompt = "Read any paragraph from a myth. Write THREE inferences: one about a character's feelings, one about why something happened, one about what will happen next. Cite the clue from the text for each.",
                Vocabulary = new List<string> { "inference", "imply", "context clue", "author's purpose", "tone" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Inference", Definition = "A logical conclusion drawn from text evidence plus prior knowledge; what the text implies but doesn't state" },
                    new FlashCard { Term = "Author's purpose", Definition = "Why the author wrote the text: to inform, to persuade, to entertain, or to express a feeling" },
                    new FlashCard { Term = "Tone", Definition = "The author's attitude toward the subject; created through word choice (somber, joyful, ironic)" }
                }
            },
            new Lesson
            {
                Id = "tpr-3", Title = "Comparing Texts", Type = LessonType.Reading,
                Content = "Many standardized tests include paired passages — two texts on a related topic — asking you to compare and contrast them.\n\nTEXT 1 (Greek):\n'When Prometheus stole fire from the gods and gave it to humans, Zeus was furious. He had Hephaestus create Pandora, and gave her a jar containing all the world's evils. Pandora's curiosity led her to open it, releasing disease and sorrow. Only Hope remained inside.'\n\nTEXT 2 (Norse):\n'The gods Odin, Vili, and Ve found the first humans — Ask and Embla — as trees on the seashore, without life or breath. Odin gave them life; Vili gave them intelligence; Ve gave them speech and sight. There was no theft, no punishment — the gifts of civilization were freely given.'\n\nCOMPARING:\nSIMILARITIES: Both explain how humans received gifts from divine beings; both involve gods deciding humanity's fate.\nDIFFERENCES: Greek myth involves theft and punishment; Norse myth gives gifts freely. Pandora brings suffering; Norse creation brings only gifts.\n\nWHAT THIS REVEALS: The Greek version shows gods jealous of human power; the Norse shows generous creators. These different attitudes reflect the different cultures that created each myth.",
                ActivityPrompt = "Find two short texts about the same topic (two versions of a myth, or two flood stories from different cultures). Create a Venn diagram with 3 similarities and 3 differences. What does the difference tell you about each culture?",
                Vocabulary = new List<string> { "compare", "contrast", "perspective", "theme", "cultural context" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Compare", Definition = "To find similarities between two or more things" },
                    new FlashCard { Term = "Contrast", Definition = "To find differences between two or more things" },
                    new FlashCard { Term = "Theme", Definition = "The central message or universal idea in a story (e.g., 'curiosity can be dangerous')" }
                }
            },
            new Lesson
            {
                Id = "tpr-4", Title = "Vocabulary & Word Parts", Type = LessonType.Reading,
                Content = "Roughly 60% of English vocabulary comes from Greek and Latin. Learning word roots, prefixes, and suffixes lets you decode thousands of unfamiliar words.\n\nGREEK ROOTS:\n• MYTH (story) → mythology, mythical\n• LOGOS (word/study) → biology, geology, psychology\n• CHRONOS (time) → chronological, chronicle\n• COSMOS (universe) → cosmic, cosmology\n• DEMOS (people) → democracy, demographic\n• GEO (earth) → geography, geology\n• HYDRO (water) → hydrology, hydrogen\n• SCOPE (look at) → telescope, microscope\n\nLATIN ROOTS:\n• TERRA (earth) → territory, terrestrial\n• AQUA (water) → aquatic, aquarium\n• VITA (life) → vital, vitamin\n• SCRIBE (write) → describe, inscription\n• PORT (carry) → transport, import\n• DICT (say) → dictate, predict\n\nSANSKRIT CONNECTIONS: 'Tri' (three in Sanskrit) = tres (Latin) = treis (Greek) = three (English). All from the same Proto-Indo-European ancestors!\n\nCOMPOUND WORDS: TELE + SCOPE = far + look = telescope. GEO + LOGY = earth + study = geology. HYDRO + PHOBIA = water + fear = hydrophobia.",
                ActivityPrompt = "Vocabulary Detective! Using the roots in this lesson, decode WITHOUT looking up first: CHRONOMETER, DEMOGRAPHIC, AQUATIC, ILLUMINATE, TRANSPORT. Then check your definitions!",
                Vocabulary = new List<string> { "root", "prefix", "suffix", "etymology", "Latin" },
                FlashCards = new List<FlashCard>
                {
                    new FlashCard { Term = "Root", Definition = "The base part of a word that carries core meaning; often from Greek or Latin (geo = earth)" },
                    new FlashCard { Term = "Prefix", Definition = "A word part added to the BEGINNING that changes the meaning (un-, re-, pre-, mis-)" },
                    new FlashCard { Term = "Suffix", Definition = "A word part added to the END that often changes the part of speech (-tion, -ology, -ful, -less)" },
                    new FlashCard { Term = "Etymology", Definition = "The history and origin of a word; knowing etymology helps decode new vocabulary" }
                }
            }
        },
        FinalQuiz = new Quiz
        {
            CourseId = "test-prep-reading",
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What is the MAIN IDEA of a passage?", Choices = new List<string> { "The most interesting detail", "What the passage is mostly about — the central point", "The first sentence", "A specific fact mentioned in the text" }, CorrectIndex = 1, Explanation = "The main idea is what the entire passage is mostly about — the central point the author is making." },
                new QuizQuestion { Question = "What is an INFERENCE?", Choices = new List<string> { "A word you don't know", "A fact stated directly in the text", "A logical conclusion drawn from text evidence and what you already know", "The author's main idea" }, CorrectIndex = 2, Explanation = "An inference is a conclusion drawn from clues in the text combined with prior knowledge — like a detective piecing together evidence." },
                new QuizQuestion { Question = "What does the Greek root CHRONOS mean?", Choices = new List<string> { "People", "Earth", "Time", "Water" }, CorrectIndex = 2, Explanation = "CHRONOS is the Greek root meaning 'time.' It appears in chronological and chronicle." },
                new QuizQuestion { Question = "If a test asks you to 'COMPARE two passages,' what should you do?", Choices = new List<string> { "Find only differences", "Find only similarities", "Find both similarities and differences", "Choose which you like better" }, CorrectIndex = 2, Explanation = "To compare two passages, identify both similarities AND differences between them." },
                new QuizQuestion { Question = "Using root knowledge: what does GEOGRAPHY most likely mean?", Choices = new List<string> { "Study of time", "Study of water", "Study of earth and its features", "Study of stars" }, CorrectIndex = 2, Explanation = "GEO = earth + GRAPHY = writing/study = the study of earth and its features." }
            }
        }
    };
}
